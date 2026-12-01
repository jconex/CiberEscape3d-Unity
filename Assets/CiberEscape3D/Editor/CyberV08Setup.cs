#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using CiberEscape3D;

/// <summary>
/// Parche v0.8 incremental: jamás llama al generador de escenas.
/// </summary>
public static class CyberV08Setup
{
    private const string Room = "Assets/CiberEscape3D/Scenes/02_Sala3D.unity";

    [MenuItem("Tools/CiberEscape 3D/07 - Aplicar joystick móvil v0.8 (sin regenerar)")]
    public static void Apply()
    {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        if(!File.Exists(Room))
        {
            EditorUtility.DisplayDialog("CiberEscape v0.8", "No existe la escena 02_Sala3D en la ruta prevista. No se modificó nada.","OK");return;
        }
        var scene=EditorSceneManager.OpenScene(Room);
        var hud=Object.FindFirstObjectByType<CyberRoomHUD>();
        if(hud==null)
        {
            EditorUtility.DisplayDialog("CiberEscape v0.8", "Falta CyberRoomHUD en la sala: revisa tu escena. No se modificó nada.","OK");return;
        }
        if(hud.GetComponent<CyberMobileHUD>()==null)hud.gameObject.AddComponent<CyberMobileHUD>();
        if(hud.GetComponent<CyberTouchControls>()==null)hud.gameObject.AddComponent<CyberTouchControls>();
        var controller=Object.FindFirstObjectByType<CyberARModeController>();
        if(controller!=null)
        {
            controller.startInAROnMobile=false; // sala 3D visible al entrar: joystick activo.
            EditorUtility.SetDirty(controller);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("CiberEscape v0.8", "Interfaz táctil instalada en 02_Sala3D. Joystick izquierdo + deslizar derecha + E > INVESTIGAR. La sala se inicia en modo 3D y el jugador puede activar AR con el botón.\n\nVerifica Player > Active Input Handling = Both y crea una APK nueva.","OK");
        Debug.Log("[CiberEscape v0.8] Joystick e interfaz táctil preparados sin regenerar escenas.");
    }

    [MenuItem("Tools/CiberEscape 3D/08 - Diagnosticar webcam PC y Vuforia v0.8")]
    public static void Diagnose()
    {
        var deviceNames=UnityEngine.WebCamTexture.devices;
        string webcams=deviceNames.Length==0?"Ninguna detectada por Unity":string.Join(", ",System.Array.ConvertAll(deviceNames,d=>d.name));
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var controller=Object.FindFirstObjectByType<CyberARModeController>();
        bool camera= false;
        foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            if(t.name=="ARCamera") {camera=true;break;}
        string flags=PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Standalone);
        bool define=System.Array.Exists(flags.Split(';'),x=>x=="CYBER_VUFORIA");
        int markers=0;
        foreach(string key in new[]{"ImageTarget_01_MENSAJES","ImageTarget_02_PHISHING","ImageTarget_03_IDENTIDAD","ImageTarget_04_ACCESO"})
            if(Resources.Load<Texture2D>("CiberEscapeMarkers/"+key)!=null)markers++;
        string result="Escena abierta: "+scene.name+"\n"+
            "Webcam(s): "+webcams+"\n"+
            "ARCamera: "+(camera?"SÍ":"NO")+"\n"+
            "Controlador AR: "+(controller!=null?"SÍ":"NO")+"\n"+
            "CYBER_VUFORIA (Standalone): "+(define?"SÍ":"NO")+"\n"+
            "PNG en Resources: "+markers+"/4\n\n"+
            "Para reconocimiento REAL en este PC: Vuforia Configuration > Play Mode > WEBCAM; elige la cámara; en Play pulsa F6 y enseña los marcadores físicos.\n"+
            "IMPORTANTE: un .exe Win64 clásico NO soporta el runtime Vuforia. El Play Mode del editor SÍ.";
        Debug.Log("[CiberEscape v0.8 webcam]\n"+result);
        EditorUtility.DisplayDialog("Diagnóstico webcam / Vuforia",result,"OK");
    }
}
#endif
