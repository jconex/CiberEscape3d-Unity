#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using CiberEscape3D;

/// <summary>
/// v1.0 - verificación NO destructiva de escenas y assets, sin ejecutar el
/// generador '01'. Los cambios 3D se construyen al iniciar la escena.
/// </summary>
public static class CyberV10Setup
{
    const string Root="Assets/CiberEscape3D/";
    static readonly string[] Screens={
        "Screen_01_MENSAJES","Screen_02_PHISHING","Screen_03_IDENTIDAD","Screen_04_ACCESO"};

    [MenuItem("Tools/CiberEscape 3D/10 - Verificar menu, creditos y sala v1.0 (SIN regenerar)")]
    public static void Validate()
    {
        int ok=0;
        string report="CiberEscape 3D v1.0 | Unity: "+Application.unityVersion+"\n";
        foreach(string key in Screens)
        {
            bool exists=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Resources/CiberEscapeScreens/"+key+".png")!=null;
            if(exists)ok++;
            report+=key+": "+(exists?"OK":"FALTA")+"\n";
        }
        foreach(string key in new[]{"SICAGLogo","RinconGameDevs","MenuBackdrop"})
        {
            bool exists=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Resources/CiberEscapeBrand/"+key+".png")!=null;
            if(exists)ok++;
            report+=key+": "+(exists?"OK":"FALTA")+"\n";
        }
        string[] paths={"01_Menu","02_Sala3D","03_Creditos"};
        foreach(var name in paths)
        {
            bool exists=File.Exists(Root+"Scenes/"+name+".unity");
            if(exists)ok++;
            report+="Escena "+name+": "+(exists?"OK":"NO EXISTE")+"\n";
        }
        report+="TOTAL "+ok+"/10 recursos/escenas encontrados.\n"+
                "Las salas 02, 03 y 04 se reservan en el menu y NO tienen escenas nuevas todavia.\n"+
                "La sala v1.0 se crea al pulsar PLAY: CyberRoomFactory + CyberRoomVisuals.\n"+
                "No uses Tools > 01, pues SOBRESCRIBE las escenas.";
        Debug.Log("[CiberEscape v1.0 VERIFICACION]\n"+report);
        EditorUtility.DisplayDialog("CiberEscape v1.0",report,"Aceptar");
    }
    [MenuItem("Tools/CiberEscape 3D/10b - Abrir menu SIN regenerar")]
    public static void OpenMenu()
    {
        string path=Root+"Scenes/01_Menu.unity";
        if(!File.Exists(path)){EditorUtility.DisplayDialog("CiberEscape","No se encuentra 01_Menu.unity","OK");return;}
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(path);
        Debug.Log("[CiberEscape v1.0] Menu abierto. Pulsa Play; no se ha regenerado ninguna escena.");
    }
}
#endif
