// Bridge Vuforia: instalar el paquete Vuforia Engine desde su portal y AÑADIR el
// scripting define CYBER_VUFORIA en Player Settings para compilar esta integración.
// No se incluye SDK propietario ni licencias en este proyecto.
using UnityEngine;
using System.Collections.Generic;
#if CYBER_VUFORIA
using Vuforia;
#endif
namespace CiberEscape3D
{
    public class VuforiaSharedDiorama : MonoBehaviour
    {
        public float modelScale=.05f; // Sala 18 m -> maqueta de 0.9 m. No caminar dentro de la maqueta.
        private GameObject model;
        private readonly Dictionary<ulong,GameObject> proxies = new Dictionary<ulong,GameObject>();
#if CYBER_VUFORIA
        private ObserverBehaviour observer;
        private void OnEnable()
        {
            observer=GetComponent<ObserverBehaviour>();
            if(observer!=null)observer.OnTargetStatusChanged += Track;
        }
        private void OnDisable()
        {
            if(observer!=null)observer.OnTargetStatusChanged -= Track;
            CyberViewMode.ARActive=false;
        }
        // Réplicas visuales en la MAQUETA. Su posición llega por NetworkTransform.
        // No confundir estas réplicas con avatares de sala física / anclajes espaciales compartidos.
        private void Update()
        {
            if(model==null || !model.activeInHierarchy)return;
            foreach(var player in Object.FindObjectsByType<CyberPlayer>(FindObjectsSortMode.None))
            {
                if(!player.IsSpawned)continue;
                ulong id=player.OwnerClientId;
                if(!proxies.TryGetValue(id,out var proxy) || proxy==null)
                {
                    proxy=GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    proxy.name="Jugador_Coop_"+id;
                    proxy.transform.SetParent(model.transform,false);
                    var collider=proxy.GetComponent<Collider>();if(collider!=null)Object.Destroy(collider);
                    var m=new Material(Shader.Find("Standard"));
                    m.color=id%2==0?new Color(.15f,.92f,.76f):new Color(.76f,.42f,.96f);
                    proxy.GetComponent<Renderer>().material=m;
                    proxies[id]=proxy;
                }
                proxy.transform.localPosition=new Vector3(player.transform.position.x,1f,player.transform.position.z);
                proxy.transform.localRotation=player.transform.rotation;
                proxy.transform.localScale=new Vector3(.52f,.8f,.52f);
            }
        }
        private void Track(ObserverBehaviour target, TargetStatus status)
        {
            bool found=status.Status==Status.TRACKED || status.Status==Status.EXTENDED_TRACKED;
            CyberViewMode.ARActive=found;
            if(found && model==null)model=CyberRoomFactory.Build("Maqueta cooperativa",transform,modelScale,false);
            if(model!=null)model.SetActive(found);
            // El estado de objetivos se sincroniza por Netcode, no por el marcador.
            // Todos deben escanear EL MISMO marcador impreso y observar un origen compartido.
        }
#endif
    }
}
