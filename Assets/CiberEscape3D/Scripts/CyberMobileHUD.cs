using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CiberEscape3D
{
    /// <summary>
    /// Interfaz móvil grande y táctil: no oculta la cámara AR si no hay reto abierto.
    /// Usa unidades lógicas, zona segura, modo vertical/horizontal y scroll.
    /// </summary>
    public sealed class CyberMobileHUD : MonoBehaviour
    {
        private GUIStyle title, normal, note, button, primary, win;
        private Vector2 scroll;
        private bool missions, help;
        // v0.9: barra táctil leída directamente desde Input.touches, como el joystick.
        // Los botones IMGUI se usan solo para dibujar, no para depender de su evento MouseUp.
        private const int CountButtons=5;
        private readonly Rect[] navigationRects=new Rect[CountButtons];
        private float pressedUntil;
        private int pressedIndex=-1;
        private static readonly Color BlueButton=new Color(.12f,.34f,.52f,.94f);
        private static readonly Color ActiveButton=new Color(.08f,.53f,.56f,.98f);
        private static readonly Color DisabledButton=new Color(.2f,.23f,.27f,.86f);
        public bool IsGameplayOverlayOpen => missions || help || (Hud != null && Hud.currentChallenge >= 0);
        private CyberRoomHUD Hud => CyberRoomHUD.Instance;
        private CyberSession Session => CyberSession.Instance;
        private CyberARModeController AR => FindFirstObjectByType<CyberARModeController>();
        private static readonly Color Cyan = new Color(.36f,.95f,.93f);

        private void EnsureStyles()
        {
            if(title!=null)return;
            title=new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold,wordWrap=true,normal={textColor=Cyan}};
            normal=new GUIStyle(GUI.skin.label){fontSize=21,wordWrap=true,normal={textColor=Color.white}};
            note=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,normal={textColor=new Color(.82f,.89f,.97f)}};
            button=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold,wordWrap=true,alignment=TextAnchor.MiddleCenter};
            primary=new GUIStyle(button){fontSize=23};
            win=new GUIStyle(title){fontSize=37,alignment=TextAnchor.MiddleCenter};
        }
        private void Update()
        {
            if (!Application.isMobilePlatform || Hud==null || Hud.currentChallenge>=0 ||
                (Session!=null && Session.HasWinner))return;
            float scale=CyberMobileGUI.Scale();
            Rect safe=CyberMobileGUI.SafeRect(scale);
            float l=safe.x+9, bottom=safe.yMax-8, w=safe.width-18;
            CalculateNavigation(l,bottom-CyberMobileGUI.BottomBarHeight,w,CyberMobileGUI.BottomBarHeight);
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch touch=Input.GetTouch(i);
                if(touch.phase!=TouchPhase.Began)continue;
                Vector2 pos=new Vector2(touch.position.x/scale,(Screen.height-touch.position.y)/scale);
                for(int actionId=0;actionId<CountButtons;actionId++)
                {
                    if(!navigationRects[actionId].Contains(pos))continue;
                    pressedIndex=actionId;pressedUntil=Time.unscaledTime+.18f;
                    ExecuteNavigation(actionId);
                    break;
                }
            }
        }
        // Orden: 0 Retos, 1 Ayuda, 2 Música, 3 AR, 4 Menú.
        // Mismas posiciones para el dibujo y para detectar las pulsaciones reales.
        private void CalculateNavigation(float l,float top,float width,float height)
        {
            const float gap=7f;
            if(CyberMobileGUI.Portrait)
            {
                float col=(width-3*gap)/2f;
                float h=(height-4*gap)/3f;
                for(int i=0;i<4;i++)
                    navigationRects[i]=new Rect(l+gap+(i%2)*(col+gap),top+gap+(i/2)*(h+gap),col,h);
                navigationRects[4]=new Rect(l+gap,top+gap+2*(h+gap),width-2*gap,h);
            }
            else
            {
                float bw=(width-6*gap)/5f;
                for(int i=0;i<5;i++)
                    navigationRects[i]=new Rect(l+gap+i*(bw+gap),top+gap,bw,height-2*gap);
            }
        }
        private void ExecuteNavigation(int id)
        {
            switch(id)
            {
                case 0: missions=!missions;help=false;break;
                case 1: help=!help;missions=false;break;
                case 2:
                    if(CyberMediaDirector.Instance!=null)
                    {
                        CyberMediaDirector.Instance.ToggleMusic();
                        Hud.ShowNotice(CyberMediaDirector.Instance.MusicEnabled?"Música activada":"Música silenciada",3f);
                    }
                    else Hud.ShowNotice("No hay un reproductor de música en esta escena.",5f);
                    break;
                case 3:
                    if(AR==null || AR.arCameraRoot==null)
                    {
                        Hud.ShowNotice("ARCamera no configurada. Abre 02_Sala3D y vincula ARCamera en CyberARModeController.",7f);
                        Debug.LogWarning("[CiberEscape v0.9] AR no disponible: falta ARCamera o controlador.");
                    }
                    else
                    {
                        missions=false;help=false;
                        AR.ToggleMode();
                        Hud.ShowNotice(AR.IsARMode?"AR activada. Busca los 4 marcadores físicos.":"Volviendo a la sala 3D.",4f);
                    }
                    break;
                case 4: Leave();break;
            }
        }
        private string ButtonText(int id)
        {
            switch(id)
            {
                case 0:return missions?"CERRAR RETOS":"RETOS";
                case 1:return help?"CERRAR AYUDA":"AYUDA";
                case 2:return CyberMediaDirector.Instance!=null && CyberMediaDirector.Instance.MusicEnabled?"MÚSICA ON":"MÚSICA OFF";
                case 3:return AR!=null && AR.IsARMode?"VOLVER A 3D":"ENTRAR AR";
                default:return "MENÚ";
            }
        }
        private void DrawNavigation(float l,float top,float w,float height)
        {
            CalculateNavigation(l,top,w,height);
            GUI.Box(new Rect(l,top,w,height),"");
            for(int i=0;i<CountButtons;i++)
            {
                bool arUnavailable=i==3 && (AR==null||AR.arCameraRoot==null);
                bool highlighted=Time.unscaledTime<pressedUntil && pressedIndex==i;
                Color prev=GUI.color;
                GUI.color=arUnavailable?DisabledButton:highlighted?ActiveButton:BlueButton;
                GUI.Box(navigationRects[i],"");
                GUI.color=Color.white;
                GUI.Label(navigationRects[i],ButtonText(i),button);
                GUI.color=prev;
            }
        }
        private void OnGUI()
        {
            if(!Application.isMobilePlatform || Hud==null)return;
            GUI.depth = 0;
            EnsureStyles();
            Matrix4x4 old=GUI.matrix;
            float scale=CyberMobileGUI.Scale();
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try { Draw(CyberMobileGUI.SafeRect(scale)); }
            finally { GUI.matrix=old; }
        }
        private void Draw(Rect safe)
        {
            float l=safe.x+9, top=safe.y+8, w=safe.width-18, bottom=safe.yMax-8;
            CyberSession s=Session;
            if(s!=null && s.HasWinner){DrawVictory(l,top,w,bottom-top,s);return;}
            int solved=s!=null?s.SolvedCount:0;
            GUI.Box(new Rect(l,top,w,72),"");
            GUI.Label(new Rect(l+12,top+7,w-24,32),"CIBERESCAPE 3D  ·  "+solved+"/4",title);
            GUI.Label(new Rect(l+12,top+40,w-24,27),
                CyberViewMode.ARCameraEnabled?"CÁMARA AR · "+CyberARDiagnostics.SeenCount+"/4 marcadores vistos":
                "SALA 3D · Misión cooperativa",note);

            if(Hud.currentChallenge>=0)
            {
                DrawQuestion(l,top+80,w,bottom-top-80,Hud.currentChallenge,s);
                return;
            }
            // Pequeño indicador de diagnóstico AR bajo la cabecera, sin tapar la escena.
            if(CyberViewMode.ARCameraEnabled)
            {
                GUI.Box(new Rect(l,top+79,w,53),"");
                GUI.Label(new Rect(l+9,top+85,w-18,47),
                    CyberARDiagnostics.Registered==4 ?
                    (CyberARDiagnostics.ActiveCount>0 ? "OBJETIVO ENFOCADO · Abriendo pista" :
                    "Busca uno de los 4 marcadores impresos. Acércate y enfoca."):
                    CyberARDiagnostics.Message, note);
            }

            float barH=CyberMobileGUI.BottomBarHeight;
            float barY=bottom-barH;
            DrawNavigation(l,barY,w,barH);
            if(Hud.HasNotice)
            {
                float hintY=CyberViewMode.ARCameraEnabled?top+136:top+80;
                GUI.Box(new Rect(l,hintY,w,55),"");
                GUI.Label(new Rect(l+8,hintY+4,w-16,47),Hud.NoticeText,note);
            }
            if(s!=null && s.DoorOpen.Value && CyberViewMode.ARCameraEnabled)
            {
                float y=barY-67;
                if(GUI.Button(new Rect(l+8,y,w-16,58),"ATRAVESAR PUERTA AR · FINALIZAR",primary))s.CompleteARRequestRpc();
            }
            if(help) {DrawHelp(l,top+143,w,barY-top-151);return;}
            if(missions)
            {
                float mh=Mathf.Min(384,barY-top-146);
                GUI.Box(new Rect(l,barY-mh-6,w,mh),"");
                GUI.Label(new Rect(l+12,barY-mh+1,w-24,35),"PRUEBAS DEL EQUIPO",title);
                float h=(mh-53)/4f;
                for(int i=0;i<4;i++)
                {
                    string name=CyberContent.StationTags[i];
                    bool solvedMission=s!=null&&s.IsSolved(i);
                    string label=(solvedMission?"✓ ":"• ")+name;
                    if(CyberViewMode.ARCameraEnabled)
                        GUI.Label(new Rect(l+18,barY-mh+40+i*h,w-36,h),label+" · ESCANEA SU MARCADOR",note);
                    else if(GUI.Button(new Rect(l+12,barY-mh+42+i*h,w-24,h-5),label,button))Hud.OpenChallenge(i);
                }
            }
        }
        private void DrawQuestion(float x,float y,float w,float h,int id,CyberSession s)
        {
            h=Mathf.Max(260,h);
            GUI.Box(new Rect(x,y,w,h),"");
            GUILayout.BeginArea(new Rect(x+12,y+12,w-24,h-24));
            scroll=GUILayout.BeginScrollView(scroll);
            GUILayout.Label(CyberContent.Titles[id],title);
            GUILayout.Space(12);
            GUILayout.Label(CyberContent.Situations[id],normal);
            GUILayout.Space(16);
            if(s!=null && s.IsSolved(id))
            {
                GUILayout.Label("✓ MISIÓN COMPLETADA",title);
                GUILayout.Label(CyberContent.Lessons[id],normal);
            }
            else
            {
                for(int a=0;a<3;a++)
                {
                    if(GUILayout.Button(((char)('A'+a))+" · "+CyberContent.Options[id,a],button,GUILayout.MinHeight(67)))
                    {
                        if(CyberContent.CorrectAnswer(id,a))
                        {
                            if(s!=null&&s.IsSpawned)s.AnswerRpc(id,a);
                        }
                        else Hud.ShowNotice("Piensa cómo proteger a la persona y sus datos.",4f);
                    }
                    GUILayout.Space(9);
                }
            }
            GUILayout.EndScrollView();
            GUILayout.Space(10);
            if(GUILayout.Button("CERRAR RETO",primary,GUILayout.Height(59)))Hud.CloseChallenge();
            GUILayout.EndArea();
        }
        private void DrawHelp(float x,float y,float w,float h)
        {
            h=Mathf.Max(185,h);
            GUI.Box(new Rect(x,y,w,h),"");
            GUILayout.BeginArea(new Rect(x+12,y+12,w-24,h-24));
            GUILayout.Label("CÓMO JUGAR EN MÓVIL",title);
            GUILayout.Label("MODO SALA 3D:\n• Joystick IZQUIERDO para caminar.\n• Desliza un dedo por la mitad DERECHA para mirar.\n• E > INVESTIGAR para abrir el ordenador cercano.\n• Resuelve 4 retos y cruza la puerta.\n\nMODO AR:\n• Pulsa ENTRAR AR y enfoca los CUATRO marcadores impresos.\n• Completa las preguntas y usa ATRAVESAR PUERTA AR.",normal);
            GUILayout.Space(8);
            GUILayout.Label("Si indica 0/4 registrados: comprueba licencia, Vuforia y el símbolo CYBER_VUFORIA.",note);
            GUILayout.EndArea();
        }
        private void DrawVictory(float x,float y,float w,float h,CyberSession s)
        {
            GUI.Box(new Rect(x,y,w,h),"");
            GUILayout.BeginArea(new Rect(x+16,y+16,w-32,h-32));
            GUILayout.FlexibleSpace();
            GUILayout.Label("🏆 ¡GANASTE!",win);
            GUILayout.Space(12);
            GUILayout.Label("+10 PUNTOS PARA EL GANADOR",title);
            GUILayout.Label("GANADOR: JUGADOR "+((ulong)s.WinnerClientId.Value+1),normal);
            GUILayout.Label("TOTAL: "+s.WinnerTotalPoints.Value+" PUNTOS",normal);
            GUILayout.FlexibleSpace();
            if(GUILayout.Button("VOLVER A COMENZAR",primary,GUILayout.Height(70)))s.RestartRoundRpc();
            GUILayout.Space(12);
            if(GUILayout.Button("SALIR AL MENÚ",button,GUILayout.Height(58)))Leave();
            GUILayout.EndArea();
        }
        private bool leaving;
        private void Leave()
        {
            if(leaving)return;
            leaving=true;
            Cursor.lockState=CursorLockMode.None;
            Cursor.visible=true;
            StartCoroutine(LeaveRoutine());
        }
        private System.Collections.IEnumerator LeaveRoutine()
        {
            if(NetworkManager.Singleton!=null && NetworkManager.Singleton.IsListening)
                NetworkManager.Singleton.Shutdown();
            // Espera un frame para que Netcode libere los objetos antes de cambiar de escena.
            yield return null;
            SceneManager.LoadScene("01_Menu");
        }
    }
}
