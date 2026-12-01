#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using CiberEscape3D;

/// <summary>Configurador seguro: no regenera ninguna escena ni instala software de terceros.</summary>
public static class CyberARSetupWizard
{
    private const string Room="Assets/CiberEscape3D/Scenes/02_Sala3D.unity";
    private const string MarkerFolder="Assets/CiberEscape3D/Resources/CiberEscapeMarkers/";
    [MenuItem("Tools/CiberEscape 3D/05 - Preparar AR movil v0.6 (sin regenerar)")]
    public static void Prepare()
    {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        if(!System.IO.File.Exists(Room))
        {
            EditorUtility.DisplayDialog("CiberEscape AR", "Falta 02_Sala3D.unity. No se ha cambiado el proyecto.","OK");return;
        }
        string[] imageNames={"ImageTarget_01_MENSAJES","ImageTarget_02_PHISHING","ImageTarget_03_IDENTIDAD","ImageTarget_04_ACCESO"};
        int ok=0;
        foreach(string name in imageNames)
        {
            string path=MarkerFolder+name+".png";
            var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(importer==null){Debug.LogError("[CiberEscape AR] PNG no encontrado: "+path);continue;}
            importer.isReadable=true;
            importer.mipmapEnabled=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            ok++;
        }
        var scene=EditorSceneManager.OpenScene(Room);
        var mode=Object.FindFirstObjectByType<CyberARModeController>();
        if(mode==null)mode=new GameObject("AR_Mode_Controller_optional").AddComponent<CyberARModeController>();
        GameObject cameraRoot=null;
        foreach(Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            if(t.name=="ARCamera") {cameraRoot=t.gameObject;break;}
        if(cameraRoot!=null)
        {
            mode.arCameraRoot=cameraRoot;
            mode.startInAROnMobile=false; // v0.8: la app inicia en modo 3D con joystick
            if(cameraRoot.GetComponent<CyberVuforiaRuntimeTargets>()==null)
                cameraRoot.AddComponent<CyberVuforiaRuntimeTargets>();
            EditorUtility.SetDirty(mode);
        }
        if(Object.FindFirstObjectByType<CyberRoomHUD>()==null)
            new GameObject("UI_Interactive_Quests").AddComponent<CyberRoomHUD>();
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortrait=true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("CiberEscape AR v0.6",
            "PNG configurados: "+ok+"/4 (Read/Write Enabled).\n"+
            "ARCamera en la escena: "+(cameraRoot!=null?"SÍ, vinculada":"NO. Créala desde GameObject > Vuforia Engine > AR Camera y repite 05.")+"\n\n"+
            "Después de instalar Vuforia y añadir la licencia, ejecuta 06 para activar CYBER_VUFORIA.\n"+
            "Los targets se crearán automáticamente al arrancar la cámara; revisa el contador 4/4 en el móvil.","OK");
    }

    [MenuItem("Tools/CiberEscape 3D/06 - Activar Vuforia CSharp (SDK instalado)")]
    public static void Define()
    {
        if(!EditorUtility.DisplayDialog("Activar enlace Vuforia",
            "Haz esto SOLO si Vuforia Engine ya está instalado, sin errores, y tienes ARCamera en escena.\n"+
            "Se añadirá CYBER_VUFORIA a Android, iOS y Windows. Si falta el SDK, el código no compilará.","SDK instalado · activar","Cancelar"))return;
        NamedBuildTarget[] targets={NamedBuildTarget.Android,NamedBuildTarget.iOS,NamedBuildTarget.Standalone};
        foreach(var t in targets)
        {
            string defines=PlayerSettings.GetScriptingDefineSymbols(t);
            var values=new System.Collections.Generic.List<string>(defines.Split(';'));
            if(!values.Contains("CYBER_VUFORIA")) values.Add("CYBER_VUFORIA");
            PlayerSettings.SetScriptingDefineSymbols(t,string.Join(";",values));
        }
        Debug.Log("[CiberEscape AR] CYBER_VUFORIA activado para Android, iOS y Windows. Espera la recompilación.");
    }
}
#endif
