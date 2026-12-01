using System;
using UnityEngine;
#if CYBER_VUFORIA
using Vuforia;
#endif
namespace CiberEscape3D
{
    /// <summary>Diagnóstico accesible para el HUD incluso sin SDK.</summary>
    public static class CyberARDiagnostics
    {
        public static string Message = "Sin marcadores AR registrados";
        public static int Registered;
        public static readonly bool[] Seen = new bool[4];
        public static readonly bool[] Tracked = new bool[4];
        public static int SeenCount { get { int total=0;foreach(bool v in Seen)if(v)total++;return total; } }
        public static int ActiveCount { get { int total=0;foreach(bool v in Tracked)if(v)total++;return total; } }
        public static void ResetTracking()
        {
            for(int i=0;i<Tracked.Length;i++)Tracked[i]=false;
            CyberViewMode.ARActive=false;
        }
    }

    /// <summary>
    /// Adjuntar a ARCamera. Registra 3 Instant Image Targets de Resources cuando
    /// el motor Vuforia ha arrancado. No requiere una Device Database descargada.
    /// Requiere Vuforia Engine instalado, licencia y CYBER_VUFORIA.
    /// </summary>
    public sealed class CyberVuforiaRuntimeTargets : MonoBehaviour
    {
        [Tooltip("Ancho real del marcador impreso, en metros (16 cm por defecto)")]
        public float printedWidthMeters = 0.16f;
        private static readonly string[] Images =
        {
            "ImageTarget_01_MENSAJES", "ImageTarget_02_PHISHING", "ImageTarget_03_IDENTIDAD", "ImageTarget_04_ACCESO"
        };
        private bool created;
#if CYBER_VUFORIA
        private void OnEnable()
        {
            VuforiaApplication.Instance.OnVuforiaStarted += RegisterTargets;
            if(VuforiaApplication.Instance.IsRunning)RegisterTargets();
        }
        private void OnDisable()
        {
            VuforiaApplication.Instance.OnVuforiaStarted -= RegisterTargets;
            CyberARDiagnostics.ResetTracking();
        }
        private void RegisterTargets()
        {
            if(created)return;
            if(VuforiaBehaviour.Instance==null)
            {
                Report("ARCamera sin VuforiaBehaviour: usa GameObject > Vuforia Engine > AR Camera.");
                return;
            }
            int ok=0;
            for(int i=0;i<Images.Length;i++)
            {
                try
                {
                    // Reutilizar targets ya configurados manualmente y evitar duplicados.
                    ImageTargetBehaviour observer=null;
                    foreach(var existing in FindObjectsByType<ImageTargetBehaviour>(FindObjectsSortMode.None))
                        if(existing.TargetName == Images[i]) {observer=existing;break;}
                    if(observer==null)
                    {
                        Texture2D texture=Resources.Load<Texture2D>("CiberEscapeMarkers/"+Images[i]);
                        if(texture==null)
                        {
                            Debug.LogError("[CiberEscape AR] No se encontró PNG en Resources: "+Images[i]);
                            continue;
                        }
                        if(!texture.isReadable)
                        {
                            Debug.LogError("[CiberEscape AR] Importa el PNG con Read/Write Enabled: "+Images[i]);
                            continue;
                        }
                        observer=VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(
                            texture,Mathf.Max(0.08f,printedWidthMeters),Images[i]);
                    }
                    if(observer==null){ Debug.LogError("[CiberEscape AR] Observer nulo: "+Images[i]);continue; }
                    var fx=observer.GetComponent<VuforiaTargetFX>();
                    if(fx==null) fx=observer.gameObject.AddComponent<VuforiaTargetFX>();
                    fx.challengeId=i;
                    fx.openChallengeWhenDetected=true;
                    ok++;
                    Debug.Log("[CiberEscape AR] Image Target registrado: "+observer.TargetName);
                }
                catch(Exception e)
                {
                    Debug.LogError("[CiberEscape AR] Error registrando "+Images[i]+": "+e);
                }
            }
            CyberARDiagnostics.Registered=ok;
            created=ok==Images.Length;
            Report(created?"AR LISTA · 4 marcadores: MENSAJES / PHISHING / IDENTIDAD / ACCESO":
                "AR INCOMPLETA · Registrados "+ok+"/"+Images.Length+". Mira Console: [CiberEscape AR]");
            // En baja luz puede ser útil optimizar el enfoque, sin garantizar soporte en todos los teléfonos.
            if(ok>0)
            {
                try{VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);}
                catch(Exception e){Debug.LogWarning("[CiberEscape AR] Autofoco no disponible: "+e.Message);}
            }
        }
#else
        private void OnEnable()
        {
            CyberARDiagnostics.Registered=0;
            CyberARDiagnostics.Message="Falta CYBER_VUFORIA o Vuforia Engine. Mira guía v0.6.";
            Debug.LogWarning("[CiberEscape AR] ARCamera no activa reconocimiento: falta integrar Vuforia o el define CYBER_VUFORIA.");
        }
#endif
        private static void Report(string msg)
        {
            CyberARDiagnostics.Message=msg;
            Debug.Log("[CiberEscape AR] "+msg);
            if(CyberRoomHUD.Instance!=null)CyberRoomHUD.Instance.ShowNotice(msg,6f);
        }
    }
}
