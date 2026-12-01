using Unity.Netcode;
using UnityEngine;

namespace CiberEscape3D
{
    [RequireComponent(typeof(CharacterController))]
    public class CyberPlayer : NetworkBehaviour
    {
        public static CyberPlayer Local;
        private CharacterController body;
        private Camera playerCamera;
        private AudioListener playerAudio;
        private Transform head;
        private float yaw, pitch, nextSend, fallSpeed;
        public float speed=3.0f;
        public Transform View => head;
        private Vector3 SpawnPosition => new Vector3(-3f+(int)(OwnerClientId%4)*1.2f,.12f,-3.8f);
        private void Awake() { body=GetComponent<CharacterController>(); }
        public override void OnNetworkSpawn()
        {
            if(IsServer)RespawnOnServer();
            head=new GameObject("ViewPoint").transform;
            head.SetParent(transform,false);
            head.localPosition=new Vector3(0,1.55f,0);
            if(IsOwner)
            {
                Local=this;
                var go=new GameObject("CyberPlayerCamera");
                go.transform.SetParent(head,false);
                playerCamera=go.AddComponent<Camera>();
                playerAudio=go.AddComponent<AudioListener>();
                playerCamera.fieldOfView=73;
                playerCamera.nearClipPlane=.04f;
                Cursor.lockState=Application.isMobilePlatform?CursorLockMode.None:CursorLockMode.Locked;
                Cursor.visible=Application.isMobilePlatform;
            }
        }
        private void Update()
        {
            if(!IsOwner || !IsSpawned)return;
            if(playerCamera!=null)playerCamera.enabled=!CyberViewMode.ARCameraEnabled;
            if(playerAudio!=null)playerAudio.enabled=!CyberViewMode.ARCameraEnabled;
            if(CyberViewMode.ARCameraEnabled || (CyberSession.Instance!=null && CyberSession.Instance.HasWinner))return;
            Vector2 move;
            if(Application.isMobilePlatform)
            {
                // Captura multitáctil separada de la interfaz y de Vuforia.
                // El host conserva la autoridad sobre el movimiento por MoveRequestRpc.
                move=CyberTouchControls.Move;
                Vector2 look=CyberTouchControls.ConsumeLookDelta();
                yaw += look.x * CyberTouchControls.LookSensitivity;
                pitch=Mathf.Clamp(pitch-look.y*CyberTouchControls.LookSensitivity,-75,75);
                if(head!=null)head.localRotation=Quaternion.Euler(pitch,0,0);
            }
            else
            {
                if(Input.GetKeyDown(KeyCode.Tab))
                    Cursor.lockState=Cursor.lockState==CursorLockMode.Locked?CursorLockMode.None:CursorLockMode.Locked;
                if(Cursor.lockState==CursorLockMode.Locked)
                {
                    yaw += Input.GetAxis("Mouse X")*2.0f;
                    pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.0f,-75,75);
                    if(head!=null)head.localRotation=Quaternion.Euler(pitch,0,0);
                }
                move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            }
            move=Vector2.ClampMagnitude(move,1);
            if(Time.time>nextSend){nextSend=Time.time+.055f;MoveRequestRpc(move,yaw);}
        }
        [Rpc(SendTo.Server)]
        private void MoveRequestRpc(Vector2 direction,float requestedYaw,RpcParams rp=default)
        {
            if(rp.Receive.SenderClientId!=OwnerClientId || direction.sqrMagnitude>1.01f)return;
            if(CyberSession.Instance!=null && CyberSession.Instance.HasWinner)return;
            if(body==null)return;
            if(!body.enabled)body.enabled=true;
            transform.rotation=Quaternion.Euler(0,Mathf.Repeat(requestedYaw,360),0);
            Vector3 horizontal=transform.TransformDirection(new Vector3(direction.x,0,direction.y));
            // CharacterController no calcula la gravedad por sí solo.
            fallSpeed=body.isGrounded ? -1.7f : Mathf.Max(-16f,fallSpeed-18f*.055f);
            body.Move((horizontal*speed+Vector3.up*fallSpeed)*.055f);
            if(!IsInsideSafeArea(transform.position))RespawnOnServer();
            if(CyberSession.Instance!=null) CyberSession.Instance.CheckExitOnServer(this);
        }
        private static bool IsInsideSafeArea(Vector3 pos)
        {
            if(pos.y < -1.15f || pos.y > 8f)return false;
            // Dentro de la sala principal.
            if(pos.z<=6.55f)return pos.z>=-6.0f && Mathf.Abs(pos.x)<=8.7f;
            // Fuera: únicamente el pasillo protegido al cruzar la puerta.
            return pos.z<=10.75f && Mathf.Abs(pos.x)<=1.75f;
        }
        // Siempre se ejecuta en el host; NetworkTransform sincroniza el teletransporte.
        public void RespawnOnServer()
        {
            if(!IsServer)return;
            if(body==null)body=GetComponent<CharacterController>();
            if(body!=null)body.enabled=false;
            transform.position=SpawnPosition;
            transform.rotation=Quaternion.identity;
            yaw=0;pitch=0;fallSpeed=0;
            if(body!=null)body.enabled=true;
        }
        public override void OnNetworkDespawn()
        {
            if(IsOwner){Local=null;Cursor.lockState=CursorLockMode.None;}
        }
    }
}
