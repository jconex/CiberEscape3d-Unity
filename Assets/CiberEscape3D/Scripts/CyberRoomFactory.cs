using UnityEngine;

namespace CiberEscape3D
{
    // Geometría 3D procedural de diseño propio. Sustituye materiales/modelos con PBR para la fase artística.
    public static class CyberRoomFactory
    {
        public static GameObject Build(string objectName="SalaDigital3D",Transform parent=null,float scale=1f,bool stations=true)
        {
            var root=new GameObject(objectName);
            if(parent!=null)root.transform.SetParent(parent,false);
            root.transform.localScale=Vector3.one*scale;
            var graphite=Mat("Metal grafito",new Color(.09f,.13f,.19f),.80f,.68f);
            var wall=Mat("Muros",new Color(.18f,.23f,.30f),.45f,.64f);
            var floor=Mat("Suelo pulido",new Color(.14f,.19f,.23f),.45f,.75f);
            var cyan=Mat("Cian iluminado",new Color(.08f,.78f,.82f),.10f,.75f,true);
            var amber=Mat("Ámbar iluminado",new Color(.99f,.62f,.13f),.05f,.7f,true);
            var purple=Mat("Violeta iluminado",new Color(.53f,.30f,.90f),.1f,.65f,true);
            var blue=Mat("Azul iluminado",new Color(.17f,.57f,.98f),.2f,.65f,true);
            var glass=Mat("Cristal",new Color(.19f,.36f,.44f),.35f,.92f);
            var steel=Mat("Acero",new Color(.43f,.48f,.54f),.88f,.89f);
            Box(root.transform,"Suelo",new Vector3(0,-.18f,0),new Vector3(18,.36f,13),floor);
            // v0.5: pasillo real y transitable detrás de la puerta. El suelo no acaba en el marco.
            Box(root.transform,"Pasillo de salida - suelo",new Vector3(0,-.18f,8.62f),new Vector3(3.9f,.36f,4.95f),floor);
            Box(root.transform,"Pasillo - lateral izquierdo",new Vector3(-1.98f,1.5f,8.62f),new Vector3(.23f,3.0f,4.95f),wall);
            Box(root.transform,"Pasillo - lateral derecho",new Vector3(1.98f,1.5f,8.62f),new Vector3(.23f,3.0f,4.95f),wall);
            Box(root.transform,"Pasillo - pared fondo",new Vector3(0,1.5f,11.1f),new Vector3(4.0f,3.0f,.25f),wall);
            for(int k=0;k<4;k++)
                Box(root.transform,"Luz pasillo " + k,new Vector3(0,2.95f,7.3f+k),new Vector3(1.0f,.045f,.18f),cyan);
            // Seguridad adicional: colisionador invisible. Si se sale de límites, CyberPlayer reubica al avatar.
            var catchFloor=Box(root.transform,"COLISION_SUELO_SEGURIDAD",new Vector3(0,-1.7f,0),new Vector3(90,.4f,90),floor);
            var catchRenderer=catchFloor.GetComponent<Renderer>();if(catchRenderer!=null)catchRenderer.enabled=false;
            Box(root.transform,"Techo",new Vector3(0,5.15f,0),new Vector3(18,.2f,13),graphite);
            Box(root.transform,"Muro sur",new Vector3(0,2.5f,-6.5f),new Vector3(18,5,.25f),wall);
            Box(root.transform,"Muro oeste",new Vector3(-9,2.5f,0),new Vector3(.25f,5,13),wall);
            Box(root.transform,"Muro este",new Vector3(9,2.5f,0),new Vector3(.25f,5,13),wall);
            Box(root.transform,"Muro norte izq",new Vector3(-5.2f,2.5f,6.5f),new Vector3(7.6f,5,.25f),wall);
            Box(root.transform,"Muro norte der",new Vector3(5.2f,2.5f,6.5f),new Vector3(7.6f,5,.25f),wall);
            Box(root.transform,"Viga puerta norte",new Vector3(0,4.15f,6.5f),new Vector3(2.8f,1.7f,.26f),graphite);
            for(int i=0;i<14;i++)
            {
                float x=-8.4f+i*1.28f;
                Box(root.transform,"Riel piso "+i,new Vector3(x,.02f,0),new Vector3(.025f,.015f,12.5f),i%2==0?cyan:steel);
                Box(root.transform,"Linea techo "+i,new Vector3(x,5f,0),new Vector3(.045f,.03f,12.5f),i%2==0?cyan:blue);
            }
            for(int j=0;j<9;j++)
            {
                float z=-5.7f+j*1.42f;
                Box(root.transform,"Junta horizontal "+j,new Vector3(0,.03f,z),new Vector3(17.8f,.012f,.025f),graphite);
            }
            for(int c=0;c<6;c++)
            {
                float x=-7.7f+c*3.05f;
                Box(root.transform,"Panel lumínico "+c,new Vector3(x,4.95f,-2.4f),new Vector3(1.4f,.05f,.2f),cyan);
                Box(root.transform,"Columna de iluminación "+c,new Vector3(x,2.6f,-6.32f),new Vector3(.075f,4.3f,.06f),c%2==0?cyan:blue);
            }
            // Ventanas panorámicas y paneles laterales.
            for(int n=0;n<4;n++)
            {
                Box(root.transform,"Panel acristalado "+n,new Vector3(-8.78f,2.8f,-4.4f+n*2.45f),new Vector3(.06f,2.4f,1.9f),glass);
                Box(root.transform,"Marco cristal "+n,new Vector3(-8.71f,2.8f,-4.4f+n*2.45f),new Vector3(.08f,2.7f,.06f),steel);
            }
            // Cuatro estaciones de investigación con geometría identificable y física.
            Station(root.transform,0,new Vector3(-5.4f,0,-2.9f),cyan,graphite,steel,stations);
            Station(root.transform,1,new Vector3(-1.7f,0,2.2f),amber,graphite,steel,stations);
            Station(root.transform,2,new Vector3(2.1f,0,-2.9f),purple,graphite,steel,stations);
            Station(root.transform,3,new Vector3(5.4f,0,2.2f),blue,graphite,steel,stations);
            // Servidor holográfico central y racks laterales.
            Box(root.transform,"Plataforma núcleo",new Vector3(0,.19f,-.2f),new Vector3(2.0f,.36f,2f),graphite);
            GameObject core=Shape(root.transform,"Núcleo 3D",PrimitiveType.Sphere,new Vector3(0,1.42f,-.2f),new Vector3(.95f,.95f,.95f),cyan);
            foreach(Collider cc in core.GetComponents<Collider>())Object.Destroy(cc);
            for(int r=0;r<4;r++)
            {
                var stand=Box(root.transform,"Rack digital " + r,new Vector3(-7.5f+r*5,1.45f,5.7f),new Vector3(1.22f,2.65f,.9f),graphite);
                for(int k=0;k<6;k++) Box(stand.transform,"LED RACK "+k,new Vector3(0,-.85f+k*.3f,-.48f),new Vector3(.8f,.075f,.04f),k%2==0?cyan:amber);
            }
            // Puerta con componentes para feedback de estado.
            GameObject door=Box(root.transform,"PUERTA FINAL",new Vector3(0,1.75f,6.37f),new Vector3(2.75f,3.5f,.34f),steel);
            door.AddComponent<CyberDoor>();
            Box(door.transform,"Estado: cerrado",new Vector3(0,.5f,-.2f),new Vector3(1.9f,.2f,.08f),amber);
            Text(root.transform,"PUERTA DE SALIDA",new Vector3(0,4.17f,6.25f),.34f,cyan,Quaternion.Euler(0,0,0));
            CyberRoomVisuals.Decorate(root.transform);
            return root;
        }
        private static Material Mat(string name,Color color,float metal,float smooth,bool emit=false)
        {
            var mat=new Material(Shader.Find("Standard")){name=name,color=color};
            mat.SetFloat("_Metallic",metal);mat.SetFloat("_Glossiness",smooth);
            if(emit){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color*.8f);}
            return mat;
        }
        private static GameObject Box(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat)
            => Shape(parent,name,PrimitiveType.Cube,pos,scale,mat);
        private static GameObject Shape(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
        {
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);
            o.transform.localPosition=pos;o.transform.localScale=scale;
            o.GetComponent<Renderer>().sharedMaterial=mat;
            return o;
        }
        private static void Text(Transform parent,string value,Vector3 pos,float size,Material col,Quaternion rot)
        {
            GameObject o=new GameObject("Texto " + value);o.transform.SetParent(parent,false);
            o.transform.localPosition=pos;o.transform.localRotation=rot;
            TextMesh t=o.AddComponent<TextMesh>();t.text=value;t.fontSize=100;t.characterSize=size/10;t.anchor=TextAnchor.MiddleCenter;
            t.color=col.color;
        }
        private static void AddMarkerOnScreen(Transform root,int id)
        {
            string[] names={"ImageTarget_01_MENSAJES","ImageTarget_02_PHISHING","ImageTarget_03_IDENTIDAD","ImageTarget_04_ACCESO"};
            if(id<0||id>=names.Length)return;
            var texture=Resources.Load<Texture2D>("CiberEscapeMarkers/"+names[id]);
            if(texture==null){Debug.LogWarning("[CiberEscape] Falta imagen Resources/CiberEscapeMarkers/"+names[id]);return;}
            GameObject card=GameObject.CreatePrimitive(PrimitiveType.Quad);
            card.name="MARCADOR REAL VUFORIA - pantalla "+id;
            card.transform.SetParent(root,false);
            card.transform.localPosition=new Vector3(1.10f,1.55f,-.22f);
            card.transform.localRotation=Quaternion.Euler(0,180,0);
            card.transform.localScale=new Vector3(.30f,.30f,1f);
            var collider=card.GetComponent<Collider>();if(collider!=null)Object.Destroy(collider);
            var shader=Shader.Find("Unlit/Texture");
            if(shader==null)shader=Shader.Find("Standard");
            var mat=new Material(shader){name="Marker pantalla "+id,mainTexture=texture};
            card.GetComponent<Renderer>().sharedMaterial=mat;
        }
        private static void AddStationScreenArt(Transform root,int id)
        {
            string[] keys={"Screen_01_MENSAJES","Screen_02_PHISHING","Screen_03_IDENTIDAD","Screen_04_ACCESO"};
            Texture2D art=Resources.Load<Texture2D>("CiberEscapeScreens/"+keys[id]);
            if(art==null){Debug.LogWarning("[CiberEscape] Falta arte de pantalla: "+keys[id]);return;}
            GameObject quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name="PANTALLA_ART_"+keys[id];quad.transform.SetParent(root,false);
            quad.transform.localPosition=new Vector3(0,1.62f,-.033f);
            quad.transform.localRotation=Quaternion.Euler(0,180,0);
            quad.transform.localScale=new Vector3(1.82f,1.04f,1);
            Object.Destroy(quad.GetComponent<Collider>());
            Shader sh=Shader.Find("Unlit/Texture");
            if(sh==null)sh=Shader.Find("Standard");
            var mat=new Material(sh){mainTexture=art,name="Arte monitor "+id};
            quad.GetComponent<Renderer>().sharedMaterial=mat;
        }
        private static void Station(Transform root,int id,Vector3 pos,Material highlight,Material graphite,Material steel,bool interactive)
        {
            GameObject s=new GameObject("Estación "+id+" "+CyberContent.StationTags[id]);
            s.transform.SetParent(root,false);s.transform.localPosition=pos;
            Box(s.transform,"Mesa metálica",new Vector3(0,.85f,0),new Vector3(2.4f,.12f,1.26f),steel);
            for(int dx=-1;dx<=1;dx+=2)
                for(int dz=-1;dz<=1;dz+=2)
                    Box(s.transform,"Soporte",new Vector3(dx*.94f,.42f,dz*.48f),new Vector3(.09f,.84f,.09f),graphite);
            Box(s.transform,"Monitor bisel",new Vector3(0,1.62f,.15f),new Vector3(2.05f,1.32f,.13f),graphite);
            Box(s.transform,"Monitor pantalla",new Vector3(0,1.62f,.054f),new Vector3(1.83f,1.06f,.033f),highlight);
            Box(s.transform,"Teclado",new Vector3(0,.955f,-.42f),new Vector3(1.4f,.045f,.44f),graphite);
            Box(s.transform,"Sensor",new Vector3(.88f,1.05f,-.43f),new Vector3(.15f,.12f,.15f),highlight);
            // Arte propio en los monitores, incluyendo la ilustración y el rótulo.
            // El marcador Vuforia original se conserva como pegatina adyacente.
            AddStationScreenArt(s.transform,id);
            AddMarkerOnScreen(s.transform,id);
            if(interactive){var station=s.AddComponent<CyberStation>();station.challengeId=id;}
        }
    }
}
