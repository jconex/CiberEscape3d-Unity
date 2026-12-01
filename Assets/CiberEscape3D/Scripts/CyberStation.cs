using UnityEngine;
namespace CiberEscape3D
{
    public class CyberStation : MonoBehaviour
    {
        public int challengeId;
        public Transform interactionPoint;
        public void Open() { if(CyberRoomHUD.Instance!=null) CyberRoomHUD.Instance.OpenChallenge(challengeId); }
    }
}
