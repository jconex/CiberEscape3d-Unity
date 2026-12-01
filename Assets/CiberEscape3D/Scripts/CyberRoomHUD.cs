using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CiberEscape3D
{
    // v0.4: interaccion por cercania + E, boton tactil, ayuda F1 y musica M.
    // No es necesario apuntar exactamente a una esquina del monitor.
    public class CyberRoomHUD : MonoBehaviour
    {
        public static CyberRoomHUD Instance;
        public int currentChallenge = -1;
        [Tooltip("Distancia horizontal maxima para investigar una mesa.")]
        public float interactionRadius = 3.0f;
        private string notice = "Acercate a un ordenador y pulsa E.";
        private float noticeTime;
        private GUIStyle head, regular, btn, small;
        private int pendingAnswer = -1;
        private CyberStation nearby;
        private CyberStation[] stations;
        private bool showHelp;
        private bool wasVictory;
        private GUIStyle victoryTitle, victoryScore, victoryButton;
        private float nextRefresh;

        private void Awake()
        {
            Instance = this;
            if(Application.isMobilePlatform && GetComponent<CyberMobileHUD>()==null)
                gameObject.AddComponent<CyberMobileHUD>();
            if(Application.isMobilePlatform && GetComponent<CyberTouchControls>()==null)
                gameObject.AddComponent<CyberTouchControls>();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            CyberSession match=CyberSession.Instance;
            bool won=match!=null && match.HasWinner;
            if (won && !wasVictory)
            {
                currentChallenge=-1;
                showHelp=false;
                Cursor.lockState=CursorLockMode.None;
                Cursor.visible=true;
            }
            if (!won && wasVictory && CyberPlayer.Local!=null && !CyberViewMode.ARCameraEnabled)
            {
                Cursor.lockState=CursorLockMode.Locked;
                Cursor.visible=false;
            }
            wasVictory=won;
            if(won)return;
            if (Input.GetKeyDown(KeyCode.F1)) ToggleHelp();
            if (Input.GetKeyDown(KeyCode.M) && CyberMediaDirector.Instance != null)
                CyberMediaDirector.Instance.ToggleMusic();

            if (currentChallenge >= 0)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) CloseChallenge();
                return;
            }

            nearby = CyberViewMode.ARCameraEnabled ? null : GetClosestStation();
            if (!CyberViewMode.ARCameraEnabled && Input.GetKeyDown(KeyCode.E) && !showHelp)
            {
                TryInteractNearby();
            }
        }

        private CyberStation GetClosestStation()
        {
            CyberPlayer local = CyberPlayer.Local;
            if (local == null || !local.IsSpawned) return null;
            if (stations == null || stations.Length == 0 || Time.unscaledTime > nextRefresh)
            {
                stations = FindObjectsByType<CyberStation>(FindObjectsSortMode.None);
                nextRefresh = Time.unscaledTime + 3f;
            }
            Vector3 pos = local.transform.position;
            float best = interactionRadius * interactionRadius;
            CyberStation result = null;
            foreach (CyberStation st in stations)
            {
                if (st == null || !st.gameObject.activeInHierarchy) continue;
                Vector3 delta = st.transform.position - pos;
                delta.y = 0;
                float d2 = delta.sqrMagnitude;
                if (d2 <= best) { best = d2; result = st; }
            }
            return result;
        }

        // v0.8: único punto de interacción para E (PC) y botón táctil (Android/iOS).
        // Calcula proximidad al pulsar para no depender del Update o de apuntar con precisión.
        public bool TryInteractNearby()
        {
            if (CyberViewMode.ARCameraEnabled || currentChallenge >= 0 || showHelp ||
                (CyberSession.Instance!=null && CyberSession.Instance.HasWinner)) return false;
            CyberStation station = GetClosestStation();
            if (station != null) { station.Open(); return true; }
            ShowNotice("Acércate a un ordenador para investigar.", 3f);
            return false;
        }
        public bool IsHelpOpen => showHelp;
        public bool HasNotice => Time.unscaledTime < noticeTime;
        public string NoticeText => notice;

        public void OpenChallenge(int id)
        {
            if (id < 0 || id >= CyberContent.NumberOfChallenges) return;
            currentChallenge = id;
            pendingAnswer = -1;
            if (CyberPlayer.Local != null) Cursor.lockState = CursorLockMode.None;
        }
        public void CloseChallenge()
        {
            currentChallenge = -1;
            if (CyberPlayer.Local != null && !CyberViewMode.ARCameraEnabled && !showHelp)
                Cursor.lockState = CursorLockMode.Locked;
        }
        public void ShowNotice(string msg, float seconds = 3.5f)
        {
            notice = msg;
            noticeTime = Time.unscaledTime + seconds;
        }
        private void Styles()
        {
            head = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = new Color(.2f, 1f, .9f) } };
            regular = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true, normal = { textColor = Color.white } };
            small = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true, normal = { textColor = new Color(.8f, .88f, .96f) } };
            btn = new GUIStyle(GUI.skin.button) { fontSize = 14, wordWrap = true, fixedHeight = 45 };
            victoryTitle = new GUIStyle(GUI.skin.label) { fontSize = 37, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(.45f,1f,.97f) } };
            victoryScore = new GUIStyle(GUI.skin.label) { fontSize = 21, alignment = TextAnchor.MiddleCenter, wordWrap = true,
                normal = { textColor = Color.white } };
            victoryButton = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold, fixedHeight = 53 };
        }
        private void OnGUI()
        {
            if (Application.isMobilePlatform) return; // v0.6: HUD táctil independiente
            if (head == null) Styles();
            CyberSession s = CyberSession.Instance;
            if (s != null && s.HasWinner) { DrawVictory(s); return; }
            int solved = s == null ? 0 : s.SolvedCount;
            GUI.Box(new Rect(8, 8, Mathf.Min(560, Screen.width - 16), 95), "");
            GUI.Label(new Rect(20, 14, Mathf.Min(515, Screen.width - 35), 30), "CIBERESCAPE 3D · " + solved + " / 4 pruebas", head);
            GUI.Label(new Rect(21, 51, Mathf.Min(510, Screen.width - 50), 43),
                CyberViewMode.ARCameraEnabled
                  ? "VUFORIA WEBCAM · " + CyberARDiagnostics.Registered + "/4 registrados · " + CyberARDiagnostics.ActiveCount + " visibles · " + CyberARDiagnostics.SeenCount + "/4 vistos"
                  : (s != null && s.DoorOpen.Value ? "¡Puerta desbloqueada! Habéis protegido la red." : "Resuelve los incidentes y abre la puerta trabajando en equipo."), small);

            if (currentChallenge < 0)
            {
                float ww = Mathf.Min(256, Screen.width * .41f);
                GUILayout.BeginArea(new Rect(Screen.width - ww - 13, 12, ww, Mathf.Min(325, Screen.height - 20)));
                GUILayout.Label("ESTACIONES", head);
                for (int i = 0; i < CyberContent.NumberOfChallenges; i++)
                {
                    string label = (s != null && s.IsSolved(i) ? "✓ " : "• ") + CyberContent.StationTags[i];
                    if (CyberViewMode.ARCameraEnabled)
                    {
                        // Los CUATRO retos AR se desbloquean exclusivamente al reconocer su propia tarjeta.
                        GUILayout.Label(label + (s == null || !s.IsSolved(i) ? " · escanea marcador" : ""), small);
                    }
                    else if(Application.isMobilePlatform)
                    {
                        if(GUILayout.Button(label,btn))OpenChallenge(i);
                    }
                    else GUILayout.Label(label, regular);
                }
                GUILayout.EndArea();
                if(CyberViewMode.ARCameraEnabled && s!=null && s.DoorOpen.Value)
                {
                    float bw=Mathf.Min(360,Screen.width-24);
                    if(GUI.Button(new Rect((Screen.width-bw)/2f,Screen.height-106,bw,53),
                        "ATRAVESAR PUERTA AR · FINALIZAR",btn))s.CompleteARRequestRpc();
                }

                // Proximidad: no requiere apuntar con el centro exacto de la camara.
                if (nearby != null && !CyberViewMode.ARCameraEnabled)
                {
                    float w = Mathf.Min(390, Screen.width - 40);
                    float x = (Screen.width - w) / 2f;
                    float y = Mathf.Max(120, Screen.height - 132);
                    GUI.Box(new Rect(x, y, w, 91), "");
                    GUI.Label(new Rect(x + 14, y + 7, w - 28, 25), "ORDENADOR: " + CyberContent.StationTags[nearby.challengeId], regular);
                    if (GUI.Button(new Rect(x + 15, y + 35, w - 30, 44), "E > INVESTIGAR", btn)) nearby.Open();
                }
                else if (!CyberViewMode.ARCameraEnabled)
                    GUI.Label(new Rect(Mathf.Max(12, Screen.width / 2f - 180), Screen.height - 106, 360, 35), "Acercate a una mesa con ordenador y pulsa E", small);

                if (CyberPlayer.Local != null && !CyberViewMode.ARCameraEnabled && Cursor.lockState == CursorLockMode.Locked)
                    GUI.Label(new Rect(Screen.width / 2f - 8, Screen.height / 2f - 14, 35, 35), "+", head);

                if (GUI.Button(new Rect(15, Screen.height - 52, 145, 40), "SALIR / MENÚ")) Leave();
                if (Time.unscaledTime < noticeTime)
                    GUI.Label(new Rect(175, Screen.height - 49, Mathf.Min(510, Screen.width - 355), 40), notice, small);
            }
            else
            {
                float w = Mathf.Min(710, Screen.width - 18), x = (Screen.width - w) / 2f;
                float y = Mathf.Max(108, Screen.height * .16f);
                float h = Mathf.Min(600, Screen.height - y - 10);
                GUI.Box(new Rect(x, y, w, h), "");
                GUILayout.BeginArea(new Rect(x + 16, y + 14, w - 32, h - 25));
                GUILayout.Label(CyberContent.Titles[currentChallenge], head);
                GUILayout.Label(CyberContent.Situations[currentChallenge], regular);
                GUILayout.Space(13);
                bool done = s != null && s.IsSolved(currentChallenge);
                if (done)
                {
                    GUILayout.Label("✓ RESUELTO POR EL EQUIPO", head);
                    GUILayout.Label(CyberContent.Lessons[currentChallenge], regular);
                }
                else
                {
                    for (int a = 0; a < 3; a++)
                    {
                        if (GUILayout.Button("  " + (char)('A' + a) + "  " + CyberContent.Options[currentChallenge, a], btn))
                        {
                            pendingAnswer = a;
                            if (CyberContent.CorrectAnswer(currentChallenge, a))
                            {
                                if (s != null && s.IsSpawned) s.AnswerRpc(currentChallenge, a);
                                else ShowNotice("La conexion aun no esta lista.");
                            }
                            else
                            {
                                if (CyberMediaDirector.Instance != null) CyberMediaDirector.Instance.Feedback(false);
                                ShowNotice("Pista: protege a la persona sin difundir el daño.", 5f);
                            }
                        }
                    }
                    if (pendingAnswer >= 0)
                        GUILayout.Label(CyberContent.CorrectAnswer(currentChallenge, pendingAnswer)
                            ? "Correcto: esperando confirmacion del anfitrion..." : notice, small);
                }
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("CERRAR RETO (ESC)", btn)) CloseChallenge();
                GUILayout.EndArea();
            }

            // Estos controles se mantienen accesibles mientras se juega.
            if (GUI.Button(new Rect(Screen.width - 261, Screen.height - 52, 122, 40), showHelp ? "CERRAR AYUDA" : "? AYUDA (F1)"))
                ToggleHelp();
            if (GUI.Button(new Rect(Screen.width - 133, Screen.height - 52, 123, 40),
                CyberMediaDirector.Instance != null && CyberMediaDirector.Instance.MusicEnabled ? "♪ MÚSICA ON" : "♫ MÚSICA OFF"))
                if (CyberMediaDirector.Instance != null) CyberMediaDirector.Instance.ToggleMusic();

            if (showHelp) DrawHelp();
        }

        private void DrawVictory(CyberSession s)
        {
            float w=Mathf.Min(680f,Screen.width-24f), h=Mathf.Min(420f,Screen.height-24f);
            float x=(Screen.width-w)*.5f, y=(Screen.height-h)*.5f;
            Color oldTint=GUI.color;
            GUI.color=new Color(0,0,0,.55f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=oldTint;
            GUI.Box(new Rect(x,y,w,h),"");
            float margin=Mathf.Min(22f,w*.05f);
            GUILayout.BeginArea(new Rect(x+margin,y+15,w-margin*2f,h-25f));
            GUILayout.Label("¡GANASTE!",victoryTitle);
            GUILayout.Space(9);
            ulong winner=(ulong)s.WinnerClientId.Value;
            ulong local=CyberPlayer.Local!=null?CyberPlayer.Local.OwnerClientId:ulong.MaxValue;
            GUILayout.Label("La red está a salvo. Habéis completado la misión.",victoryScore);
            GUILayout.Space(9);
            GUILayout.Label("GANADOR: JUGADOR "+(winner+1)+(winner==local?"  (TÚ)":""),victoryScore);
            GUILayout.Label("+10 PUNTOS PARA EL GANADOR",victoryScore);
            GUILayout.Label("PUNTOS TOTALES: "+s.WinnerTotalPoints.Value,victoryScore);
            GUILayout.Label("Ronda "+s.RoundNumber.Value+" · Resultado validado por el anfitrión.",small);
            GUILayout.FlexibleSpace();
            if(GUILayout.Button("VOLVER A COMENZAR",victoryButton))s.RestartRoundRpc();
            GUILayout.Space(5);
            if(GUILayout.Button("SALIR AL MENÚ",btn))Leave();
            GUILayout.EndArea();
        }

        private void ToggleHelp()
        {
            showHelp = !showHelp;
            if (CyberPlayer.Local != null && currentChallenge < 0 && !CyberViewMode.ARCameraEnabled)
                Cursor.lockState = showHelp ? CursorLockMode.None : CursorLockMode.Locked;
        }
        private void DrawHelp()
        {
            float w = Mathf.Min(535, Screen.width - 20), x = (Screen.width - w) / 2;
            float h = Mathf.Min(380, Screen.height - 35), y = (Screen.height - h) / 2;
            GUI.Box(new Rect(x, y, w, h), "MANUAL DE JUEGO");
            GUILayout.BeginArea(new Rect(x + 20, y + 26, w - 40, h - 44));
            GUILayout.Label("CÓMO JUGAR", head);
            GUILayout.Label("WASD: caminar   |   Ratón: mirar   |   TAB: liberar/capturar puntero", regular);
            GUILayout.Label("Acércate a cualquier monitor. Aparecerá INVESTIGAR. Pulsa E o el botón.", regular);
            GUILayout.Label("Marca A, B o C. Las soluciones valen para todo el equipo.", regular);
            GUILayout.Label("ESC: cerrar reto   |   F1: ayuda   |   M: música ON/OFF", regular);
            GUILayout.Label("Móvil AR: usa botones táctiles de ESTACIONES y enfoca los marcadores.", regular);
            GUILayout.Label("Objetivo: completar las 4 investigaciones y abrir la puerta norte.", small);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("ENTENDIDO · VOLVER AL JUEGO", btn))
            {
                ToggleHelp();
            }
            GUILayout.EndArea();
        }

        private void Leave()
        {
            Cursor.lockState = CursorLockMode.None;
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening) NetworkManager.Singleton.Shutdown();
            SceneManager.LoadScene("01_Menu");
        }
    }
}
