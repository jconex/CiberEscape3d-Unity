using Unity.Netcode;
using UnityEngine;
namespace CiberEscape3D
{
    // Importante: el delegado de aprobación NO se serializa en escenas Unity.
    // Reasignarlo siempre en Awake para impedir que se conecten >4 clientes.
    [RequireComponent(typeof(NetworkManager))]
    public class CyberNetworkRules : MonoBehaviour
    {
        private void Awake()
        {
            var manager=GetComponent<NetworkManager>();
            manager.NetworkConfig.ConnectionApproval=true;
            manager.ConnectionApprovalCallback=(request,response)=>
            {
                bool canJoin=manager.ConnectedClientsIds.Count<4;
                response.Approved=canJoin;
                response.CreatePlayerObject=canJoin;
                response.Reason=canJoin?"":"La partida está completa (4/4).";
                response.Pending=false;
            };
            DontDestroyOnLoad(gameObject);
        }
    }
}
