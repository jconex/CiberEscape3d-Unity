using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CiberEscape3D
{
    /// <summary>
    /// v1.0 - menú de PC y móvil con layouts independientes y créditos siempre
    /// accesibles. No utiliza Canvas ni librerías de terceros.
    /// </summary>
    public class CyberMenu : MonoBehaviour
    {
        public static bool LaunchAROnNextRoom;
        public string ipAddress="127.0.0.1";
        public string portText="7777";
        public string status="Preparado. Empieza como host o entra por IP privada.";
        private Vector2 mobileScroll,desktopScroll;
        private bool showingHelp, showingSettings;
        private Texture2D brandLogo,menuBackdrop;
        private GUIStyle title,subtitle,button,body;
        private static readonly Color Cyan=new Color(.23f,.94f,.96f);
        private static readonly Color White=new Color(.94f,.98f,1f);
        private void OnEnable(){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        private void Awake()
        {
            brandLogo=Resources.Load<Texture2D>("CiberEscapeBrand/SICAGLogo");
            menuBackdrop=Resources.Load<Texture2D>("CiberEscapeBrand/MenuBackdrop");
        }
        private void Start()
        {
            if(NetworkManager.Singleton!=null&&NetworkManager.Singleton.IsListening)
                NetworkManager.Singleton.Shutdown();
        }
        private ushort Port=>ushort.TryParse(portText,out ushort p)?p:(ushort)7777;
        private NetworkManager Manager=>NetworkManager.Singleton;
        private static GUIStyle Label(int size,Color color,bool bold=false,bool wrap=false)
        {
            return new GUIStyle(GUI.skin.label)
            {fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,wordWrap=wrap,
             alignment=TextAnchor.MiddleLeft,normal={textColor=color}};
        }
        private void InitStyles()
        {
            title=Label(31,White,true);subtitle=Label(17,Cyan,true);
            body=Label(15,White,false,true);
            button=new GUIStyle(GUI.skin.button){fontSize=16,fontStyle=FontStyle.Bold,fixedHeight=45};
        }
        private static void Fill(Rect r,Color c)
        {
            Color prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;
        }
        private void DrawBackdrop(Rect r)
        {
            if(menuBackdrop!=null)
            {
                Color prev=GUI.color;GUI.color=new Color(1,1,1,.64f);
                GUI.DrawTexture(r,menuBackdrop,ScaleMode.StretchToFill);
                GUI.color=prev;
            }
            else Fill(r,new Color(.025f,.085f,.16f));
        }
        private void OnGUI()
        {
            if(title==null)InitStyles();
            if(Application.isMobilePlatform)DrawMobileMenu();
            else DrawDesktopMenu();
        }
        private void DrawDesktopMenu()
        {
            float w=Mathf.Min(750,Screen.width-30),x=(Screen.width-w)/2;
            float h=Mathf.Min(780,Screen.height-20),y=(Screen.height-h)/2;
            Rect box=new Rect(x,y,w,h);
            DrawBackdrop(box);
            GUI.Box(box,"");
            Rect content=new Rect(x+24,y+18,w-48,h-32);
            GUILayout.BeginArea(content);
            desktopScroll=GUILayout.BeginScrollView(desktopScroll,false,true);
            GUILayout.Label("CIBERESCAPE 3D",title);
            GUILayout.Label("GUARDIANES DE LA RED · COOPERATIVO",subtitle);
            GUILayout.Label("4 misiones: ciberacoso, phishing, identidad y seguridad de acceso. Explora una sala 3D y colabora para abrir la puerta final.",body);
            GUILayout.Space(4);
            GUILayout.BeginHorizontal();
            if(brandLogo!=null)GUILayout.Label(brandLogo,GUILayout.Width(72),GUILayout.Height(72));
            GUILayout.BeginVertical();
            GUILayout.Label("SICAG · Sistemas Informáticos Canarios",subtitle);
            GUILayout.Label("Compartiendo Tecnología...",body);
            GUILayout.EndVertical();GUILayout.EndHorizontal();
            GUILayout.Space(9);
            GUILayout.Label("RED LOCAL: el anfitrión crea la sala y los clientes usan su IP privada.",body);
            GUILayout.BeginHorizontal();
            GUILayout.Label("IP Host",body,GUILayout.Width(66));ipAddress=GUILayout.TextField(ipAddress,GUILayout.Width(190));
            GUILayout.Label("Puerto",body,GUILayout.Width(55));portText=GUILayout.TextField(portText,GUILayout.Width(86));
            GUILayout.EndHorizontal();
            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("JUGAR SOLO",button))StartHost();
            if(GUILayout.Button("CREAR SALA · HOST",button))StartHost();
            if(GUILayout.Button("UNIRME · CLIENTE",button))JoinClient();
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("ENTRAR AR",button)){LaunchAROnNextRoom=true;StartHost();}
            if(GUILayout.Button("CRÉDITOS",button))SceneManager.LoadScene("03_Creditos");
            if(GUILayout.Button("AYUDA",button)){showingHelp=!showingHelp;showingSettings=false;}
            if(GUILayout.Button("AJUSTES",button)){showingSettings=!showingSettings;showingHelp=false;}
            GUILayout.EndHorizontal();
            if(showingHelp)GUILayout.Label("PC: WASD caminar · Ratón mirar · E investigar · TAB liberar ratón · F1 ayuda · M música · F6 cámara AR (si está configurada).",body);
            if(showingSettings)GUILayout.Label("En PC: DX11 y ventana Game. En móvil: gira el dispositivo para jugar; joystick izquierda, deslizar derecha para mirar. La dirección IP se cambia antes de conectar.",body);
            GUILayout.Label("Estado: "+status,body);
            GUILayout.Space(8);
            GUILayout.Label("SALAS DISPONIBLES",subtitle);
            for(int i=0;i<CyberRoomCatalog.Rooms.Length;i++)
            {
                CyberRoomCatalog.Room r=CyberRoomCatalog.Rooms[i];
                if(r.Enabled)
                {
                    if(GUILayout.Button(r.Title+"  ·  DISPONIBLE",button))CyberRoomCatalog.Select(i);
                }
                else GUILayout.Label("[BLOQUEADA] "+r.Title,body);
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
        private void DrawMobileMenu()
        {
            Matrix4x4 previous=GUI.matrix;
            float scale=CyberMobileGUI.Scale();
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try
            {
                Rect safe=CyberMobileGUI.SafeRect(scale);
                bool portrait=CyberMobileGUI.Portrait;
                float w=Mathf.Min(portrait?460:880,safe.width-10);
                float x=safe.x+(safe.width-w)/2f,y=safe.y+4;
                float h=safe.height-8;
                Rect outer=new Rect(x,y,w,h);
                DrawBackdrop(outer);GUI.Box(outer,"");
                float pad=12f;
                float head=portrait?130f:100f;
                float footer=portrait?60f:55f;
                DrawMobileHeader(new Rect(x+pad,y+6,w-pad*2,head-6),portrait);
                Rect scrollArea=new Rect(x+pad,y+head,w-pad*2,h-head-footer-9);
                float contentH=portrait?980f:760f;
                Rect view=new Rect(0,0,scrollArea.width-15,contentH);
                mobileScroll=GUI.BeginScrollView(scrollArea,mobileScroll,view,false,true);
                DrawMobileContent(view,portrait);
                GUI.EndScrollView();
                float footY=y+h-footer+1;
                Fill(new Rect(x+pad,footY-3,w-pad*2,2),Cyan);
                float half=(w-3*pad)/2;
                if(MobileButton(new Rect(x+pad,footY+4,half,footer-12),"CRÉDITOS",true))
                    SceneManager.LoadScene("03_Creditos");
                if(MobileButton(new Rect(x+2*pad+half,footY+4,half,footer-12),"AYUDA",false))
                {showingHelp=!showingHelp;showingSettings=false;mobileScroll=Vector2.zero;}
            }
            finally{GUI.matrix=previous;}
        }
        private void DrawMobileHeader(Rect r,bool portrait)
        {
            GUI.Label(new Rect(r.x,r.y,r.width,33),"CIBERESCAPE 3D",Label(portrait?28:30,Cyan,true));
            GUI.Label(new Rect(r.x,r.y+30,r.width,21),"GUARDIANES DE LA RED · COOPERATIVO",Label(portrait?14:16,White,true));
            if(brandLogo!=null)
                GUI.DrawTexture(new Rect(r.x+3,r.y+54,portrait?67:58,portrait?67:52),brandLogo,ScaleMode.ScaleToFit,true);
            float sx=r.x+(portrait?77:70);
            GUI.Label(new Rect(sx,r.y+56,r.width-(sx-r.x),23),"SICAG",Label(24,White,true));
            GUI.Label(new Rect(sx,r.y+78,r.width-(sx-r.x),18),"Sistemas Informáticos Canarios",Label(portrait?13:16,White));
            GUI.Label(new Rect(sx,r.y+97,r.width-(sx-r.x),18),"Compartiendo Tecnología...",Label(portrait?13:15,Cyan,true));
        }
        private static bool MobileButton(Rect r,string text,bool emphasis=false,bool enabled=true)
        {
            Color old=GUI.color;
            GUI.color=enabled?(emphasis?new Color(.22f,.85f,.91f):new Color(.55f,.85f,1f)):new Color(.45f,.51f,.61f);
            GUIStyle s=new GUIStyle(GUI.skin.button)
            {fontSize=r.height>48?21:17,fontStyle=FontStyle.Bold,wordWrap=true,alignment=TextAnchor.MiddleCenter};
            GUI.enabled=enabled;
            bool hit=GUI.Button(r,text,s);
            GUI.enabled=true;GUI.color=old;return hit;
        }
        private void DrawMobileContent(Rect area,bool portrait)
        {
            float w=area.width,cy=7;
            GUI.Label(new Rect(0,cy,w,portrait?65:45),
                "Explora 4 investigaciones: MENSAJES · PHISHING · IDENTIDAD · ACCESO. Juega en 3D o activa AR para escanear marcadores.",
                Label(portrait?17:18,White,false,true));
            cy+=portrait?73:50;
            float bh=portrait?52:48,gap=portrait?7:6;
            if(MobileButton(new Rect(0,cy,w,bh),"JUGAR SOLO",true)){LaunchAROnNextRoom=false;StartHost();}cy+=bh+gap;
            if(MobileButton(new Rect(0,cy,w,bh),"CREAR SALA · HOST")){LaunchAROnNextRoom=false;StartHost();}cy+=bh+gap;
            if(MobileButton(new Rect(0,cy,w,bh),"UNIRME · CLIENTE")){LaunchAROnNextRoom=false;JoinClient();}cy+=bh+gap;
            if(MobileButton(new Rect(0,cy,w,bh),"ENTRAR AR")){LaunchAROnNextRoom=true;StartHost();}cy+=bh+gap;
            if(MobileButton(new Rect(0,cy,w,bh),"AJUSTES"))
            {showingSettings=!showingSettings;showingHelp=false;}cy+=bh+gap;
            if(showingSettings)
            {
                GUI.Label(new Rect(0,cy,w,46),"Conexión LAN: configura la IP y el puerto antes de unirte.",Label(17,Cyan,false,true));cy+=49;
                GUI.Label(new Rect(0,cy,75,44),"IP Host",Label(17,White,true));
                ipAddress=GUI.TextField(new Rect(79,cy,w-79,44),ipAddress,new GUIStyle(GUI.skin.textField){fontSize=22});cy+=48;
                GUI.Label(new Rect(0,cy,75,44),"Puerto",Label(17,White,true));
                portText=GUI.TextField(new Rect(79,cy,w-79,44),portText,new GUIStyle(GUI.skin.textField){fontSize=22});cy+=51;
            }
            if(showingHelp)
            {GUI.Label(new Rect(0,cy,w,118),"CONTROLES: joystick izquierdo para caminar · deslizar el lado derecho para mirar · E para investigar. En AR apunta a los marcadores impresos.",Label(18,White,false,true));cy+=124;}
            GUI.Label(new Rect(0,cy,w,42),"Estado: "+status,Label(15,White,false,true));cy+=49;
            Fill(new Rect(0,cy,w,2),Cyan);cy+=8;
            GUI.Label(new Rect(0,cy,w,34),"SALAS DISPONIBLES",Label(23,Cyan,true));cy+=40;
            for(int i=0;i<4;i++)
            {
                var room=CyberRoomCatalog.Rooms[i];
                if(MobileButton(new Rect(0,cy,w,portrait?44:42),
                    room.Enabled?(i==0?"01 · CIBERSEGURIDAD · ACTIVA":room.Title):
                    (i+1).ToString("00")+" · PRÓXIMAMENTE",room.Enabled,room.Enabled))
                    CyberRoomCatalog.Select(i);
                cy+=(portrait?49:47);
            }
        }
        private void StartHost()
        {
            if(!CheckNetworkReady())return;
            if(Manager.IsListening){status="Ya hay una sesión activa. Cierra primero la sesión anterior.";return;}
            try
            {
                CyberSession.NewMatch();
                var transport=Manager.GetComponent<UnityTransport>();
                transport.SetConnectionData("127.0.0.1",Port,"0.0.0.0");
                Debug.Log($"[CiberEscape HOST] Arrancando UDP 0.0.0.0:{Port}; Unity={Application.unityVersion}");
                if(!Manager.StartHost())
                {status="StartHost devolvió false. Revisa Netcode en Console.";return;}
                status="HOST ACTIVO en UDP "+Port+". Cargando sala...";
                Manager.SceneManager.LoadScene(CyberRoomCatalog.Rooms[CyberRoomCatalog.SelectedRoomIndex].SceneName,LoadSceneMode.Single);
            }
            catch(System.Exception ex){status="Error al iniciar HOST: "+ex.Message;Debug.LogException(ex);}
        }
        private bool CheckNetworkReady()
        {
            if(Manager==null){status="Falta NetworkManager en 01_Menu.";return false;}
            if(Manager.GetComponent<UnityTransport>()==null){status="Falta UnityTransport.";return false;}
            if(Manager.NetworkConfig.PlayerPrefab==null){status="Falta prefab de jugador.";return false;}
            if(Manager.NetworkConfig.Prefabs.NetworkPrefabsLists==null || Manager.NetworkConfig.Prefabs.NetworkPrefabsLists.Count==0)
            {status="Falta NetworkPrefabsList.";return false;}
            return true;
        }
        private void JoinClient()
        {
            if(!CheckNetworkReady())return;
            if(Manager.IsListening){status="Ya existe una sesión activa.";return;}
            try
            {
                var transport=Manager.GetComponent<UnityTransport>();
                transport.SetConnectionData(ipAddress.Trim(),Port);
                status=Manager.StartClient()?"Conectando a "+ipAddress.Trim()+":"+Port+"...":"StartClient devolvió false. Revisa Console.";
            }
            catch(System.Exception ex){status="Error al conectar: "+ex.Message;Debug.LogException(ex);}
        }
    }
}
