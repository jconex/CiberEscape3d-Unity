using UnityEngine;

namespace CiberEscape3D
{
    /// <summary>
    /// Dos interfaces independientes: escritorio (pixeles sin escalar) y movil
    /// (coordenadas logicas, zona segura y botones adaptados a dedo).
    /// Compatible con Unity 6.3; no requiere paquetes adicionales.
    /// </summary>
    public static class CyberMobileGUI
    {
        public static bool IsTouchLayout => Application.isMobilePlatform;
        public static bool Portrait => Screen.height > Screen.width;
        // Igual en HUD y joystick: evita que los botones se solapen.
        public static float BottomBarHeight => Portrait ? 204f : 90f;
        public static float Scale()
        {
            if (!IsTouchLayout) return 1f; // PC: sin cambios
            // Marco lógico reducido v0.8: interfaz táctil ~10-15 % mayor.
            // En apaisado mantenemos unas 740 x 430 unidades; en vertical 360 x 660.
            float s = Portrait
                ? Mathf.Min(Screen.width / 360f, Screen.height / 660f)
                : Mathf.Min(Screen.width / 740f, Screen.height / 430f);
            return Mathf.Max(.75f, s);
        }
        public static Rect SafeRect(float s)
        {
            Rect a = Screen.safeArea;
            return new Rect(a.x / s, (Screen.height-a.yMax)/s, a.width/s, a.height/s);
        }
    }
}
