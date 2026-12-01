using UnityEngine;

namespace CiberEscape3D
{
    /// <summary>
    /// v0.8: controles de sala 3D táctiles. Multitouch real (un dedo joystick,
    /// otro dedo mira), sin paquetes nuevos. Ocultos en PC y cuando funciona AR.
    /// Utiliza Input Legacy existente en el proyecto: Player > Active Input Handling = Both.
    /// </summary>
    public sealed class CyberTouchControls : MonoBehaviour
    {
        public static Vector2 Move { get; private set; }
        public static float LookSensitivity = 0.17f; // grados por pixel físico
        private static Vector2 lookDelta;
        private int moveFinger=-1, lookFinger=-1;
        private Vector2 moveCenterLogical;
        private GUIStyle caption, action, hint;
        private Texture2D disc;
        private CyberMobileHUD mobile;

        public static Vector2 ConsumeLookDelta()
        {
            Vector2 d=lookDelta;
            lookDelta=Vector2.zero;
            return d;
        }

        private void Awake()
        {
            mobile=GetComponent<CyberMobileHUD>();
            CreateDisc();
        }
        private void OnDisable() { ResetInput(); }
        private void OnDestroy()
        {
            if(disc!=null)Destroy(disc);
            ResetInput();
        }
        private void ResetInput()
        {
            Move=Vector2.zero;
            lookDelta=Vector2.zero;
            moveFinger=-1;lookFinger=-1;
        }
        private bool EnabledForGameplay()
        {
            if(!Application.isMobilePlatform || CyberViewMode.ARCameraEnabled)return false;
            if(CyberSession.Instance!=null && CyberSession.Instance.HasWinner)return false;
            if(CyberPlayer.Local==null || !CyberPlayer.Local.IsSpawned)return false;
            if(CyberRoomHUD.Instance!=null && CyberRoomHUD.Instance.IsHelpOpen)return false;
            if(mobile!=null && mobile.IsGameplayOverlayOpen)return false;
            return true;
        }
        private void Update()
        {
            if(!EnabledForGameplay()) {ResetInput();return;}
            float scale=CyberMobileGUI.Scale();
            Rect safe=CyberMobileGUI.SafeRect(scale);
            ComputeRects(safe,out Vector2 stick,out float radius,out Rect interact,out float topOfBar);
            bool moveAlive=false,lookAlive=false;
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                Vector2 pos=new Vector2(t.position.x/scale, (Screen.height-t.position.y)/scale);
                bool finished=t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled;
                if(t.phase==TouchPhase.Began)
                {
                    if(interact.Contains(pos))
                    {
                        if(CyberRoomHUD.Instance!=null)CyberRoomHUD.Instance.TryInteractNearby();
                        continue;
                    }
                    if(moveFinger<0 && Vector2.Distance(pos,stick)<=radius*1.5f)
                    {
                        moveFinger=t.fingerId;
                        moveCenterLogical=stick;
                    }
                    else if(lookFinger<0 && pos.x>=safe.center.x && pos.y>safe.y+95 && pos.y<topOfBar-10)
                    {
                        lookFinger=t.fingerId;
                    }
                }
                if(t.fingerId==moveFinger)
                {
                    if(finished){moveFinger=-1;Move=Vector2.zero;}
                    else
                    {
                        Vector2 delta=(pos-moveCenterLogical)/radius;
                        // Abajo de la pantalla es movimiento hacia atrás.
                        Move=Vector2.ClampMagnitude(new Vector2(delta.x,-delta.y),1f);
                        moveAlive=true;
                    }
                }
                if(t.fingerId==lookFinger)
                {
                    if(finished)lookFinger=-1;
                    else
                    {
                        // Input.GetTouch deltaPosition es física, no lógica.
                        lookDelta+=new Vector2(t.deltaPosition.x,t.deltaPosition.y);
                        lookAlive=true;
                    }
                }
            }
            if(moveFinger>=0 && !moveAlive){moveFinger=-1;Move=Vector2.zero;}
            if(lookFinger>=0 && !lookAlive)lookFinger=-1;
        }

        private static void ComputeRects(Rect safe,out Vector2 stick,out float radius,out Rect interact,out float barY)
        {
            float barHeight=CyberMobileGUI.BottomBarHeight;
            barY=safe.yMax-8f-barHeight;
            radius=CyberMobileGUI.Portrait?57f:61f;
            float cy=barY-(CyberMobileGUI.Portrait?88f:91f);
            stick=new Vector2(safe.x+radius+22f,cy);
            interact=new Rect(safe.xMax-184f,cy-43f,164f,86f);
        }
        private void PrepareStyles()
        {
            if(caption!=null)return;
            caption=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=Color.white}};
            action=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true,normal={textColor=Color.white}};
            hint=new GUIStyle(GUI.skin.label){fontSize=16,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.7f,.94f,1f)}};
        }
        private void OnGUI()
        {
            if(!EnabledForGameplay())return;
            GUI.depth=-30; // encima del paisaje; los diálogos están ocultando estos controles.
            PrepareStyles();
            float scale=CyberMobileGUI.Scale();
            Rect safe=CyberMobileGUI.SafeRect(scale);
            ComputeRects(safe,out Vector2 stick,out float radius,out Rect interact,out float barY);
            Matrix4x4 old=GUI.matrix;
            Color oldColor=GUI.color;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try
            {
                GUI.color=new Color(.12f,.57f,.75f,.62f);
                GUI.DrawTexture(new Rect(stick.x-radius,stick.y-radius,radius*2,radius*2),disc);
                Vector2 thumb=stick+new Vector2(Move.x,-Move.y)*radius*.53f;
                GUI.color=new Color(.32f,.91f,1f,.92f);
                GUI.DrawTexture(new Rect(thumb.x-26,thumb.y-26,52,52),disc);
                GUI.color=Color.white;
                GUI.Label(new Rect(stick.x-radius,stick.y+radius+1,radius*2,26),"MOVER",caption);
                GUI.color=new Color(.03f,.30f,.48f,.82f);
                GUI.Box(interact,"");
                GUI.color=Color.white;
                GUI.Label(interact,"E  >  INVESTIGAR",action);
                // El gesto derecho gira cámara, aun cuando no haya marcador AR.
                if(safe.width>680)
                    GUI.Label(new Rect(safe.center.x-60,barY-46,200,25),"DESLIZA PARA MIRAR",hint);
            }
            finally {GUI.color=oldColor;GUI.matrix=old;}
        }
        private void CreateDisc()
        {
            const int size=96;
            disc=new Texture2D(size,size,TextureFormat.RGBA32,false);
            disc.name="CiberEscape joystick circular propio";
            disc.wrapMode=TextureWrapMode.Clamp;
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float dist=Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(size*.5f,size*.5f));
                float alpha=Mathf.Clamp01((size*.5f-dist)/2.2f);
                pixels[y*size+x]=new Color(1,1,1,alpha);
            }
            disc.SetPixels(pixels);disc.Apply();
        }
    }
}
