#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using CiberEscape3D;

/// <summary>Repara la interfaz y prepara los cuatro Image Targets. Nunca regenera escenas.</summary>
public static class CyberV09Setup
{
    private const string ScenePath="Assets/CiberEscape3D/Scenes/02_Sala3D.unity";
    private const string MarkerPath="Assets/CiberEscape3D/Resources/CiberEscapeMarkers/";
    private static readonly string[] Targets={
        "ImageTarget_01_MENSAJES","ImageTarget_02_PHISHING",
        "ImageTarget_03_IDENTIDAD","ImageTarget_04_ACCESO"
    };

    [MenuItem("Tools/CiberEscape 3D/09 - Aplicar controles y 4 targets v0.9 (sin regenerar)")]
    public static void Apply()
    {
        if(!File.Exists(ScenePath))
        {
            EditorUtility.DisplayDialog("CiberEscape v0.9","No se encuentra 02_Sala3D.unity. No se han modificado escenas.","OK");return;
        }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        int images=0;
        foreach(string target in Targets)
        {
            var importer=AssetImporter.GetAtPath(MarkerPath+target+".png") as TextureImporter;
            if(importer==null){Debug.LogError("[CiberEscape v0.9] Falta PNG: "+target);continue;}
            bool changed=!importer.isReadable || importer.mipmapEnabled ||
                         importer.textureCompression!=TextureImporterCompression.Uncompressed;
            if(changed)
            {
                importer.isReadable=true;
                importer.mipmapEnabled=false;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            images++;
        }
        var scene=EditorSceneManager.OpenScene(ScenePath);
        var hud=Object.FindFirstObjectByType<CyberRoomHUD>();
        if(hud==null)
        {
            EditorUtility.DisplayDialog("CiberEscape v0.9","No existe CyberRoomHUD en la escena. Revisa qué escena estás actualizando.","OK");return;
        }
        if(hud.GetComponent<CyberMobileHUD>()==null)hud.gameObject.AddComponent<CyberMobileHUD>();
        if(hud.GetComponent<CyberTouchControls>()==null)hud.gameObject.AddComponent<CyberTouchControls>();
        var mode=Object.FindFirstObjectByType<CyberARModeController>();
        if(mode==null)mode=new GameObject("AR_Mode_Controller_optional").AddComponent<CyberARModeController>();
        GameObject camera=null;
        foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            if(t.name=="ARCamera"){camera=t.gameObject;break;}
        if(camera!=null)
        {
            mode.arCameraRoot=camera;
            mode.startInAROnMobile=false;
            if(camera.GetComponent<CyberVuforiaRuntimeTargets>()==null)
                camera.AddComponent<CyberVuforiaRuntimeTargets>();
            EditorUtility.SetDirty(mode);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        string report="Marcadores PNG: "+images+"/4\n"+
            "Botones: RETOS, AYUDA, MUSICA, AR y MENU (tacto directo)\n"+
            "Joystick y E permanecen sin cambios\n"+
            "ARCamera: "+(camera!=null?"vinculada":"NO ENCONTRADA; crea una ARCamera Vuforia y repite el paso 09")+"\n\n"+
            "Elige Android como plataforma de compilacion y genera una APK nueva.\n"+
            "No ejecutes '01 - Crear escenas y multijugador'.";
        Debug.Log("[CiberEscape v0.9] "+report);
        EditorUtility.DisplayDialog("CiberEscape v0.9 - actualizado",report,"OK");
    }
}
#endif
