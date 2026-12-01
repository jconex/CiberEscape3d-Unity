using UnityEngine;
using UnityEngine.UI;

public class WebcamController : MonoBehaviour
{
    public RawImage pantallaWebcam; 
    private WebCamTexture webcamTexture;

    // Escribe aquí el nombre exacto de la cámara que quieres usar (opcional)
    [SerializeField] private string nombreCamaraDeseada = "S23 Ultra de Almeida (Windows Virtual Camera)"; 

    void Start()
    {
        // 1. Verificar si hay cámaras disponibles
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No se detectó ninguna webcam.");
            return;
        }

        // Imprimir todas las cámaras disponibles en la consola para saber sus nombres exactos
        for (int i = 0; i < WebCamTexture.devices.Length; i++)
        {
            Debug.Log($"Cámara [{i}]: {WebCamTexture.devices[i].name} | ¿Es frontal?: {WebCamTexture.devices[i].isFrontFacing}");
        }

        string camaraAUsar = "";

        // 2. Método A: Buscar por el nombre exacto configurado en el Inspector
        foreach (var dispositivo in WebCamTexture.devices)
        {
            if (dispositivo.name == nombreCamaraDeseada)
            {
                camaraAUsar = dispositivo.name;
                break;
            }
        }

        // 3. Método B (Failsafe): Si no encuentra el nombre, o no configuraste ninguno,
        // elige la primera cámara disponible por defecto.
        if (string.IsNullOrEmpty(camaraAUsar))
        {
            camaraAUsar = WebCamTexture.devices[0].name;
            Debug.LogWarning("No se encontró la cámara deseada. Usando la cámara por defecto: " + camaraAUsar);
        }

        // 4. Inicializar e iniciar la cámara seleccionada
        // (Opcional: puedes definir resolución y FPS deseados, ej: 1280, 720, 30)
        webcamTexture = new WebCamTexture(camaraAUsar);
        
        pantallaWebcam.texture = webcamTexture;
        webcamTexture.Play();
    }
}
