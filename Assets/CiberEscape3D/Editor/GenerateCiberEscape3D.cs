#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using CiberEscape3D;

public static class GenerateCiberEscape3D
{
    private const string Root="Assets/CiberEscape3D/";
    [MenuItem("Tools/CiberEscape 3D/00 - Configurar Unity 6.3 y DX11")]
    public static void SetupGraphics()
    {
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new [] { GraphicsDeviceType.Direct3D11 });
        PlayerSettings.companyName = "CiberEscape Educativo";
        PlayerSettings.productName = "CiberEscape 3D - Guardianes de la Red";
        Debug.Log("[CiberEscape] Windows x64: Direct3D11 configurado. Editor: usar -force-d3d11 si se necesita forzarlo.");
        EditorUtility.DisplayDialog("CiberEscape - Unity 6.3 LTS", "Configurado Windows x64 con Direct3D11 (DX11). Para entrada WASD/raton: Player > Active Input Handling = Both o Input Manager (Old).", "OK");
    }

    // v0.5: NO regenera escenas. Revisa sólo los cambios añadidos por el parche.
    [MenuItem("Tools/CiberEscape 3D/04 - Comprobar parche v0.5 (sin regenerar escenas)")]
    public static void VerifyV05()
    {
        string message="Unity: "+Application.unityVersion+"\n";
        string[] names={"ImageTarget_01_MENSAJES","ImageTarget_02_PHISHING","ImageTarget_03_IDENTIDAD","ImageTarget_04_ACCESO"};
        int found=0;
        foreach(string name in names)
            if(Resources.Load<Texture2D>("CiberEscapeMarkers/"+name)!=null)found++;
        message+="Targets visibles en pantallas: "+found+"/4\n";
        foreach(string name in new[]{"01_Menu","02_Sala3D","03_Creditos"})
        {
            bool ok=System.IO.File.Exists(Root+"Scenes/"+name+".unity");
            message+="Escena "+name+": "+(ok?"OK":"FALTA")+"\n";
        }
        message+="DX11: "+string.Join(", ",System.Array.ConvertAll(
            PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64),g=>g.ToString()))+"\n";
        message+="Vitoria y reinicio: CyberSession + CyberRoomHUD cargados desde scripts.\n";
        message+="Si abres 01_Menu y entras como Host, la geometria se reconstruye con pasillo seguro.";
        Debug.Log("[CiberEscape v0.5 DIAGNOSTICO]\n"+message);
        EditorUtility.DisplayDialog("CiberEscape v0.5 - Comprobacion",message,"OK");
    }

    [MenuItem("Tools/CiberEscape 3D/01 - Crear escenas y multijugador")]
    public static void Generate()
    {
        if(!EditorUtility.DisplayDialog("CiberEscape 3D", "Se crearán las escenas 01 Menú, 02 Sala3D, 03 Créditos y el avatar de red. Guarda antes tu proyecto.","Crear","Cancelar"))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        // Configurar la API del ejecutable Windows antes de guardar escenas.
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new [] { GraphicsDeviceType.Direct3D11 });
        Folder("Assets/CiberEscape3D","Resources");
        Folder("Assets/CiberEscape3D","Scenes");
        GameObject avatar=CreatePlayerPrefab();
        NetworkPrefabsList prefabList = CreateNetworkPrefabList(avatar);
        var scene0=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Camera cam=AddCamera(new Vector3(0,2,-9),new Vector3(0,2,0));
        cam.backgroundColor=new Color(.025f,.075f,.11f);
        new GameObject("Menu_CiberEscape").AddComponent<CyberMenu>();
        GameObject net=new GameObject("NetworkManager_DoNotDestroyOnLoad");
        UnityTransport transport=net.AddComponent<UnityTransport>();
        NetworkManager manager=net.AddComponent<NetworkManager>();
        manager.NetworkConfig.NetworkTransport=transport;
        manager.NetworkConfig.PlayerPrefab=avatar;
        // CRITICO: registrar el avatar en una lista de prefabs de Netcode.
        if (manager.NetworkConfig.Prefabs.NetworkPrefabsLists == null)
            manager.NetworkConfig.Prefabs.NetworkPrefabsLists = new System.Collections.Generic.List<NetworkPrefabsList>();
        manager.NetworkConfig.Prefabs.NetworkPrefabsLists.Clear();
        manager.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(prefabList);
        manager.NetworkConfig.EnableSceneManagement=true;
        manager.NetworkConfig.ConnectionApproval=true;
        // El componente CyberNetworkRules instala la política de admisión en Awake.
        net.AddComponent<CyberNetworkRules>();
        // Registro en la escena: guardar prefab y prefabList para la siguiente compilacion.
        EditorSceneManager.SaveScene(scene0,Root+"Scenes/01_Menu.unity");

        var scene1=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var state=new GameObject("Networked_GameState_SceneObject");
        state.AddComponent<NetworkObject>();state.AddComponent<CyberSession>();
        new GameObject("3D_Room_Procedural").AddComponent<CyberSceneSetup>();
        new GameObject("UI_Interactive_Quests").AddComponent<CyberRoomHUD>();
        new GameObject("AR_Mode_Controller_optional").AddComponent<CyberARModeController>();
        var md=new GameObject("Media_Ambiente_Sonidos_Video").AddComponent<CyberMediaDirector>();
        md.ambient=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Media/Audio/ciberescape_suspense_original.wav");
        md.correct=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Media/Audio/acierto.wav");
        md.incorrect=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Media/Audio/reintento.wav");
        md.detected=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Media/Audio/encontrado.wav");
        md.video=AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Root+"Media/Video/microvideo_convivenvia.mp4");
        // La cámara del jugador se genera al conectarse.
        EditorSceneManager.SaveScene(scene1,Root+"Scenes/02_Sala3D.unity");
        var scene2=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        new GameObject("Creditos_Contenido").AddComponent<CyberCredits>();
        EditorSceneManager.SaveScene(scene2,Root+"Scenes/03_Creditos.unity");
        EditorBuildSettings.scenes=new[]{
          new EditorBuildSettingsScene(Root+"Scenes/01_Menu.unity",true),
          new EditorBuildSettingsScene(Root+"Scenes/02_Sala3D.unity",true),
          new EditorBuildSettingsScene(Root+"Scenes/03_Creditos.unity",true)
        };
        EditorSceneManager.OpenScene(Root+"Scenes/01_Menu.unity");
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Proyecto generado", "Listas 3 escenas, estado cooperativo y avatar con NetworkTransform. Abre 01_Menu y pulsa PLAY.","Entendido");
    }
    // Actualiza una escena 02 ya generada SIN regenerar ni sobrescribir el resto.
    [MenuItem("Tools/CiberEscape 3D/03 - Aplicar musica + ayuda + control AR a escena existente")]
    public static void ApplyV04ToCurrentRoom()
    {
        const string roomPath = Root+"Scenes/02_Sala3D.unity";
        if(!System.IO.File.Exists(roomPath))
        {
            EditorUtility.DisplayDialog("CiberEscape", "No se encontro 02_Sala3D.unity. Primero genera las escenas desde el menu 01.", "OK");
            return;
        }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(roomPath);
        CyberMediaDirector media=Object.FindFirstObjectByType<CyberMediaDirector>();
        if(media==null) media=new GameObject("Media_Ambiente_Sonidos_Video").AddComponent<CyberMediaDirector>();
        media.ambient=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Media/Audio/ciberescape_suspense_original.wav");
        media.musicVolume=.22f;
        EditorUtility.SetDirty(media);
        CyberRoomHUD hud=Object.FindFirstObjectByType<CyberRoomHUD>();
        if(hud==null) hud=new GameObject("UI_Interactive_Quests").AddComponent<CyberRoomHUD>();
        EditorUtility.SetDirty(hud);
        var controller=Object.FindFirstObjectByType<CyberARModeController>();
        if(controller==null) controller=new GameObject("AR_Mode_Controller_optional").AddComponent<CyberARModeController>();
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("CiberEscape v0.4", "Escena 02 actualizada sin tocar las escenas de menu o creditos. Pulsa Play desde 01_Menu; F1 abre la ayuda, E interactua cerca, M conmuta la musica. Para AR asigna ARCamera al controlador.", "OK");
    }

    [MenuItem("Tools/CiberEscape 3D/02 - Diagnosticar escena y red")]
    public static void Diagnose()
    {
        string info = "Editor: " + Application.unityVersion + "\n";
        var scene = EditorSceneManager.GetActiveScene();
        info += "Escena: " + scene.name + "\n";
        var nm = Object.FindFirstObjectByType<NetworkManager>();
        info += "NetworkManager: " + (nm != null ? "OK" : "NO ENCONTRADO") + "\n";
        if (nm != null)
        {
            info += "Transport: " + (nm.GetComponent<UnityTransport>() != null ? "OK" : "FALTA") + "\n";
            info += "Avatar: " + (nm.NetworkConfig.PlayerPrefab != null ? nm.NetworkConfig.PlayerPrefab.name : "FALTA") + "\n";
            info += "Lista de prefabs: " + (nm.NetworkConfig.Prefabs.NetworkPrefabsLists != null ? nm.NetworkConfig.Prefabs.NetworkPrefabsLists.Count.ToString() : "NULL") + "\n";
            info += "Aprobacion: " + nm.NetworkConfig.ConnectionApproval + "\n";
        }
        info += "DX Windows x64: " + string.Join(", ", System.Array.ConvertAll(PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64), x => x.ToString()));
        Debug.Log("[CiberEscape DIAGNOSTICO]\n" + info);
        EditorUtility.DisplayDialog("Diagnostico CiberEscape", info, "OK");
    }

    private static NetworkPrefabsList CreateNetworkPrefabList(GameObject avatar)
    {
        string path = Root + "Resources/CiberEscapeNetworkPrefabs.asset";
        var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(path);
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            AssetDatabase.CreateAsset(list, path);
        }
        if (!list.Contains(avatar)) list.Add(new NetworkPrefab { Prefab = avatar });
        EditorUtility.SetDirty(list);
        return list;
    }

    private static Camera AddCamera(Vector3 pos,Vector3 at)
    {
        GameObject go=new GameObject("Main Camera");go.tag="MainCamera";
        go.transform.position=pos;go.transform.LookAt(at);
        var cam=go.AddComponent<Camera>();go.AddComponent<AudioListener>();return cam;
    }
    private static void Folder(string parent,string name)
    {
        if(!AssetDatabase.IsValidFolder(parent+"/"+name))AssetDatabase.CreateFolder(parent,name);
    }
    private static GameObject CreatePlayerPrefab()
    {
        string path=Root+"Resources/CyberPlayerAvatar.prefab";
        GameObject go=new GameObject("CyberPlayerAvatar");
        var cc=go.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.29f;cc.center=new Vector3(0,.9f,0);
        go.AddComponent<NetworkObject>();go.AddComponent<NetworkTransform>();go.AddComponent<CyberPlayer>();
        GameObject mesh=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        mesh.name="Avatar_3D";mesh.transform.SetParent(go.transform,false);
        mesh.transform.localPosition=new Vector3(0,.9f,0);mesh.transform.localScale=new Vector3(.52f,.80f,.52f);
        var collider=mesh.GetComponent<Collider>();Object.DestroyImmediate(collider);
        string matPath = Root + "Resources/AvatarAzul.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat=new Material(Shader.Find("Standard")) { color=new Color(.10f,.72f,.84f) };
            AssetDatabase.CreateAsset(mat, matPath);
        }
        mat.SetFloat("_Metallic",.5f);mat.SetFloat("_Glossiness",.7f);
        mesh.GetComponent<Renderer>().sharedMaterial=mat;
        var prefab=PrefabUtility.SaveAsPrefabAsset(go,path);
        EditorUtility.SetDirty(prefab);
        Object.DestroyImmediate(go);return prefab;
    }
}
#endif
