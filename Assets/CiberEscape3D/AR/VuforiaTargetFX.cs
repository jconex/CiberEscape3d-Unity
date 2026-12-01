using UnityEngine;
using UnityEngine.Video;
#if CYBER_VUFORIA
using Vuforia;
#endif
namespace CiberEscape3D
{
    // Para cada Image Target: inspector -> challengeId 0,1,2,3 y adjuntar Audio/Video opcionales.
    // Este puente solo se compila con el paquete Vuforia + define CYBER_VUFORIA.
    public class VuforiaTargetFX : MonoBehaviour
    {
        [Range(0,3)]public int challengeId;
        public AudioClip foundSound;
        public VideoClip educationalVideo;
        [Tooltip("Abrir la investigacion al detectar el marcador, una sola vez por deteccion")]
        public bool openChallengeWhenDetected = true;
        private bool wasVisible;
        private AudioSource source;
        private GameObject visual;
#if CYBER_VUFORIA
        private ObserverBehaviour target;
        private void OnEnable()
        {
            target=GetComponent<ObserverBehaviour>();
            if(target!=null)target.OnTargetStatusChanged+=OnStatus;
        }
        private void OnDisable()
        {
            if(target!=null)target.OnTargetStatusChanged-=OnStatus;
            wasVisible=false;
        }
        private void OnStatus(ObserverBehaviour tracked,TargetStatus status)
        {
            bool visible=status.Status==Status.TRACKED || status.Status==Status.EXTENDED_TRACKED;
            if(challengeId>=0 && challengeId<CyberARDiagnostics.Tracked.Length)
            {
                CyberARDiagnostics.Tracked[challengeId]=visible;
                if(visible) CyberARDiagnostics.Seen[challengeId]=true;
                CyberViewMode.ARActive=CyberARDiagnostics.ActiveCount>0;
                if(visible && !wasVisible)
                    CyberARDiagnostics.Message="DETECTADO: "+CyberContent.StationTags[challengeId]+" · "+CyberARDiagnostics.SeenCount+"/4";
            }
            if(visible && visual==null)CreateVisual();
            if(visual!=null)visual.SetActive(visible);
            if(visible && !wasVisible)
            {
                if(source!=null && foundSound!=null)source.PlayOneShot(foundSound);
                if(CyberRoomHUD.Instance!=null)
                {
                    CyberRoomHUD.Instance.ShowNotice("Marcador " + CyberContent.StationTags[challengeId] + " detectado",4f);
                    if(openChallengeWhenDetected) CyberRoomHUD.Instance.OpenChallenge(challengeId);
                }
            }
            wasVisible=visible;
        }
#endif
        private void CreateVisual()
        {
            visual=new GameObject("Evidencia_3D_AR");
            visual.transform.SetParent(transform,false);
            visual.transform.localPosition=new Vector3(0,.06f,0);
            GameObject obj=GameObject.CreatePrimitive(challengeId==0?PrimitiveType.Capsule:challengeId==1?PrimitiveType.Cube:PrimitiveType.Sphere);
            obj.transform.SetParent(visual.transform,false);
            obj.transform.localScale=new Vector3(.08f,.11f,.08f);
            var mat=new Material(Shader.Find("Standard"));mat.color=CyberContent.Colors[challengeId];
            obj.GetComponent<Renderer>().sharedMaterial=mat;
            GameObject text=new GameObject("Título evidencia");text.transform.SetParent(visual.transform,false);
            text.transform.localPosition=new Vector3(0,.15f,0);
            var mesh=text.AddComponent<TextMesh>();mesh.text=CyberContent.StationTags[challengeId];mesh.anchor=TextAnchor.MiddleCenter;mesh.fontSize=70;mesh.characterSize=.0008f;mesh.color=Color.white;
            source=visual.AddComponent<AudioSource>();source.spatialBlend=.5f;
            if(educationalVideo!=null)
            {
                var panel=GameObject.CreatePrimitive(PrimitiveType.Quad);
                panel.name="Video educativo";panel.transform.SetParent(visual.transform,false);
                panel.transform.localPosition=new Vector3(.15f,.07f,0);
                panel.transform.localScale=new Vector3(.21f,.13f,1);
                var vp=panel.AddComponent<VideoPlayer>();vp.playOnAwake=false;vp.isLooping=true;
                vp.source=VideoSource.VideoClip;vp.clip=educationalVideo;
                vp.renderMode=VideoRenderMode.MaterialOverride;
                vp.targetMaterialRenderer=panel.GetComponent<Renderer>();
                vp.targetMaterialProperty="_MainTex";vp.Play();
            }
        }
    }
}
