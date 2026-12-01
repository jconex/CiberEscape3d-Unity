using UnityEngine;
namespace CiberEscape3D
{
    public class CyberSceneSetup : MonoBehaviour
    {
        public void Start()
        {
            CyberRoomFactory.Build(stations:true);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.35f,.40f,.48f);
            RenderSettings.fog=true;
            RenderSettings.fogColor=new Color(.09f,.13f,.18f);
            RenderSettings.fogDensity=.013f;
            for(int i=0;i<4;i++)
            {
                var lamp=new GameObject("Luz de sala "+i);
                lamp.transform.position=new Vector3(-6+i*4f,4.65f,i%2==0?2.3f:-2.3f);
                var li=lamp.AddComponent<Light>();li.type=LightType.Point;
                li.range=10;li.intensity=2.2f;li.color=new Color(.52f,.80f,1f);
            }
        }
    }
    public class CyberDoor : MonoBehaviour
    {
        private Vector3 closedPosition;
        private void Start() {closedPosition=transform.localPosition;}
        private void Update()
        {
            bool open=CyberSession.Instance!=null && CyberSession.Instance.DoorOpen.Value;
            Vector3 target=closedPosition+(open?Vector3.up*4.2f:Vector3.zero);
            transform.localPosition=Vector3.MoveTowards(transform.localPosition,target,5f*Time.deltaTime);
        }
    }
    public static class CyberViewMode {public static bool ARActive=false; public static bool ARCameraEnabled=false;}
}
