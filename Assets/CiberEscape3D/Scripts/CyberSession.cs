using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace CiberEscape3D
{
    // v0.5: estado de la sala + victoria validada por el servidor + rondas cooperativas.
    public class CyberSession : NetworkBehaviour
    {
        public static CyberSession Instance { get; private set; }
        public NetworkVariable<int> Solved = new NetworkVariable<int>(0);
        public NetworkVariable<int> LastSolvedByPlayer = new NetworkVariable<int>(-1);
        public NetworkVariable<bool> DoorOpen = new NetworkVariable<bool>(false);
        public NetworkVariable<long> WinnerClientId = new NetworkVariable<long>(-1);
        public NetworkVariable<int> WinnerTotalPoints = new NetworkVariable<int>(0);
        public NetworkVariable<int> RoundNumber = new NetworkVariable<int>(1);

        // Solo existe en el host. Sobrevive al reinicio de una ronda, no a una nueva sala.
        private static readonly Dictionary<ulong, int> Scores = new Dictionary<ulong, int>();
        public static void NewMatch() { Scores.Clear(); }
        public bool HasWinner => WinnerClientId.Value >= 0;
        public int SolvedCount
        {
            get { int n=0, mask=Solved.Value; for(int i=0;i<CyberContent.NumberOfChallenges;i++) if((mask&(1<<i))!=0)n++; return n; }
        }
        public bool IsSolved(int id) => id>=0 && id<CyberContent.NumberOfChallenges && (Solved.Value&(1<<id))!=0;

        private void Awake() { Instance=this; }
        public override void OnNetworkSpawn()
        {
            Solved.OnValueChanged += OnSolvedChange;
            DoorOpen.OnValueChanged += OnDoorChange;
            Debug.Log("[CyberSession] Estado cooperativo y victoria sincronizados.");
        }
        public override void OnNetworkDespawn()
        {
            Solved.OnValueChanged -= OnSolvedChange;
            DoorOpen.OnValueChanged -= OnDoorChange;
        }
        private void OnDestroy() { if (Instance==this) Instance=null; }
        private void OnSolvedChange(int prev,int now) { Debug.Log("[CyberSession] Pruebas resueltas: "+SolvedCount); }
        private void OnDoorChange(bool prev,bool now) { Debug.Log("[CyberSession] Puerta "+(now?"abierta":"cerrada")); }

        [Rpc(SendTo.Server)]
        public void AnswerRpc(int id,int answer,RpcParams rpc=default)
        {
            if(!IsServer || HasWinner || id<0 || id>=CyberContent.NumberOfChallenges || answer<0 || answer>2) return;
            if(IsSolved(id) || !CyberContent.CorrectAnswer(id,answer)) return;
            ulong sender=rpc.Receive.SenderClientId;
            if(NetworkManager==null || !NetworkManager.ConnectedClients.ContainsKey(sender))return;
            Solved.Value |= (1<<id);
            LastSolvedByPlayer.Value=(int)sender;
            if(Solved.Value==(1<<CyberContent.NumberOfChallenges)-1)DoorOpen.Value=true;
        }

        // No existe botón para regalar puntos: el servidor comprueba la posición del avatar.
        public void CheckExitOnServer(CyberPlayer player)
        {
            if(!IsServer || player==null || !DoorOpen.Value || HasWinner) return;
            Vector3 p=player.transform.position;
            // La puerta se encuentra en la pared norte, z=6.37. Hay un pasillo seguro fuera.
            if(p.z<7.45f || p.z>10.8f || Mathf.Abs(p.x)>1.42f || p.y<-.5f || p.y>2.5f) return;
            AwardVictoryOnServer(player.OwnerClientId);
        }

        // En AR la sala es una maqueta: el móvil no cruza físicamente la puerta virtual.
        // El jugador pulsa el botón de salida después de resolver los cuatro desafíos.
        [Rpc(SendTo.Server)]
        public void CompleteARRequestRpc(RpcParams rpc=default)
        {
            if(!IsServer || !DoorOpen.Value || HasWinner || NetworkManager==null ||
               !NetworkManager.ConnectedClients.ContainsKey(rpc.Receive.SenderClientId))return;
            AwardVictoryOnServer(rpc.Receive.SenderClientId);
        }
        private void AwardVictoryOnServer(ulong id)
        {
            if(!IsServer || !DoorOpen.Value || HasWinner)return;
            int current=Scores.TryGetValue(id,out int oldScore)?oldScore:0;
            Scores[id]=current+10;
            WinnerClientId.Value=(long)id;
            WinnerTotalPoints.Value=Scores[id];
            Debug.Log($"[CiberEscape VICTORIA] Jugador {id+1} +10; acumulado={Scores[id]}; ronda={RoundNumber.Value}");
        }

        // Cualquier jugador conectado puede reiniciar DESPUÉS de la victoria.
        // Se mantiene la misma sala LAN y los acumulados de la sesión.
        [Rpc(SendTo.Server)]
        public void RestartRoundRpc(RpcParams rpc=default)
        {
            if(!IsServer || !HasWinner || NetworkManager==null ||
               !NetworkManager.ConnectedClients.ContainsKey(rpc.Receive.SenderClientId)) return;
            Solved.Value=0;
            LastSolvedByPlayer.Value=-1;
            DoorOpen.Value=false;
            WinnerClientId.Value=-1;
            WinnerTotalPoints.Value=0;
            RoundNumber.Value++;
            foreach(var p in FindObjectsByType<CyberPlayer>(FindObjectsSortMode.None))
                if(p!=null && p.IsSpawned)p.RespawnOnServer();
            Debug.Log("[CiberEscape] Ronda reiniciada, puntuaciones conservadas.");
        }
    }
}
