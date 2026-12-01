using UnityEngine;

namespace CiberEscape3D
{
    // Conmutador opcional de vision sala virtual / camara AR de Vuforia.
    // Asigna el GameObject ARCamera en el inspector despues de instalar Vuforia.
    // Nunca depende de Vuforia en tiempo de compilacion.
    public class CyberARModeController : MonoBehaviour
    {
        [Tooltip("Arrastra aqui la ARCamera creada con GameObject > Vuforia Engine > AR Camera")]
        public GameObject arCameraRoot;
        public bool startInAROnMobile = false; // v0.8: abrir en sala 3D, AR se activa desde botón
        public KeyCode toggleKey = KeyCode.F6;
        public bool showToggle = true;
        private bool arMode;
        public bool IsARMode => arMode;
        public void ToggleMode() => SetMode(!arMode);
        private GameObject virtualRoom;

        private void Awake()
        {
            if (arCameraRoot == null)
            {
                foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (t.name == "ARCamera") { arCameraRoot = t.gameObject; break; }
            }
            // Registrar los PNG originales cuando se active el VuforiaBehaviour.
            // El componente también compila si aún no se ha instalado Vuforia.
            if(arCameraRoot != null && arCameraRoot.GetComponent<CyberVuforiaRuntimeTargets>() == null)
                arCameraRoot.AddComponent<CyberVuforiaRuntimeTargets>();
            bool startAR=CyberMenu.LaunchAROnNextRoom || (Application.isMobilePlatform && startInAROnMobile);
            CyberMenu.LaunchAROnNextRoom=false;
            SetMode(arCameraRoot!=null && startAR);
            if(startAR && arCameraRoot==null)
                Debug.LogWarning("[CiberEscape] Entrar AR solicitado: falta ARCamera en 02_Sala3D.");
        }
        private void Update()
        {
            if(virtualRoom==null)
            {
                foreach(var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if(t.name=="SalaDigital3D") {virtualRoom=t.gameObject;break;}
            }
            if(virtualRoom!=null && virtualRoom.activeSelf==arMode)virtualRoom.SetActive(!arMode);
            if (arCameraRoot != null && Input.GetKeyDown(toggleKey)) SetMode(!arMode);
        }
        private void SetMode(bool enable)
        {
            if (arCameraRoot == null) enable = false;
            arMode = enable;
            CyberViewMode.ARCameraEnabled = enable;
            CyberViewMode.ARActive = false;
            if (arCameraRoot != null) arCameraRoot.SetActive(enable);
            if (virtualRoom != null) virtualRoom.SetActive(!enable);
            if (CyberPlayer.Local != null)
            {
                var hud = CyberRoomHUD.Instance;
                if (hud != null && hud.currentChallenge >= 0) hud.CloseChallenge();
                Cursor.lockState = enable ? CursorLockMode.None : CursorLockMode.Locked;
            }
        }
        private void OnGUI()
        {
            if (Application.isMobilePlatform || !showToggle || arCameraRoot == null) return;
            float x = Mathf.Max(165, Screen.width / 2f - 87);
            if (GUI.Button(new Rect(x, Screen.height - 52, 174, 40),
                arMode ? "VOLVER A SALA 3D (F6)" : "ACTIVAR CAMARA AR (F6)")) SetMode(!arMode);
        }
        private void OnDestroy()
        {
            CyberViewMode.ARCameraEnabled = false;
            CyberViewMode.ARActive = false;
        }
    }
}
