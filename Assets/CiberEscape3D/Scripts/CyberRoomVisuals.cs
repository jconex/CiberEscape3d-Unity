using UnityEngine;

namespace CiberEscape3D
{
    /// <summary>
    /// v1.0 - decoración 3D original del vestíbulo. No altera el suelo,
    /// la puerta, el movimiento, las colisiones del juego ni el estado Netcode.
    /// Recursos incluidos en Resources/CiberEscapeBrand y CiberEscapeScreens.
    /// </summary>
    public static class CyberRoomVisuals
    {
        private static Material Emission(string name,Color c)
        {
            Shader shader=Shader.Find("Standard");
            var m=new Material(shader){name=name,color=c};
            m.SetFloat("_Metallic",.25f);m.SetFloat("_Glossiness",.84f);
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*.85f);
            return m;
        }
        private static GameObject Cube(Transform parent,string name,Vector3 pos,Vector3 scale,Material material,bool collider=false)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name=name;go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=material;
            if(!collider)Object.Destroy(go.GetComponent<Collider>());
            return go;
        }
        private static void Picture(Transform parent,string name,string resource,Vector3 pos,Vector2 size,Quaternion rotation)
        {
            Texture2D t=Resources.Load<Texture2D>(resource);
            if(t==null){Debug.LogWarning("[CiberEscape] Falta textura: "+resource);return;}
            var go=GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name=name;go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;go.transform.localRotation=rotation;
            go.transform.localScale=new Vector3(size.x,size.y,1);
            Object.Destroy(go.GetComponent<Collider>());
            Shader sh=Shader.Find("Unlit/Transparent");
            if(sh==null)sh=Shader.Find("Unlit/Texture");
            if(sh==null)sh=Shader.Find("Standard");
            var mat=new Material(sh){name=name+" Material",mainTexture=t};
            go.GetComponent<Renderer>().sharedMaterial=mat;
        }
        private static void Sign(Transform parent,string text,Vector3 pos,float charSize,Color color)
        {
            var t=new GameObject("Rótulo: "+text);t.transform.SetParent(parent,false);
            t.transform.localPosition=pos;
            t.transform.localRotation=pos.z>=0?Quaternion.Euler(0,180,0):Quaternion.identity;
            var mesh=t.AddComponent<TextMesh>();mesh.text=text;mesh.fontSize=90;
            mesh.characterSize=charSize;mesh.anchor=TextAnchor.MiddleCenter;
            mesh.color=color;
        }
        public static void Decorate(Transform root)
        {
            if(root.Find("DECORACION_SICAG_V10")!=null)return;
            var parent=new GameObject("DECORACION_SICAG_V10").transform;
            parent.SetParent(root,false);
            var cyan=Emission("Cian neón",new Color(.05f,.78f,1f));
            var metal=Emission("Azul tecnología",new Color(.06f,.16f,.30f));
            var gold=Emission("Ámbar borde monitor",new Color(.95f,.56f,.04f));
            // Emblema suspendido y plataforma de luz para presentación.
            Cube(parent,"Base pedestal central",new Vector3(0,.37f,-.22f),new Vector3(2.7f,.20f,2.5f),metal);
            for(int k=0;k<28;k++)
            {
                float a=k*Mathf.PI*2/28;
                var pos=new Vector3(Mathf.Cos(a)*1.28f,.50f,Mathf.Sin(a)*1.18f-.22f);
                var seg=Cube(parent,"Aro LED "+k,pos,new Vector3(.27f,.032f,.11f),cyan);
                seg.transform.localRotation=Quaternion.Euler(0,-k*360f/28f,0);
            }
            // El logo mira hacia el punto de aparición de jugadores (-Z).
            Picture(parent,"Logotipo SICAG en pedestal","CiberEscapeBrand/SICAGLogo",
                new Vector3(0,1.48f,-.79f),new Vector2(1.10f,1.10f),Quaternion.Euler(0,180,0));
            var light=new GameObject("Luz cian del pedestal");light.transform.SetParent(parent,false);
            light.transform.localPosition=new Vector3(0,1.70f,-.25f);
            var l=light.AddComponent<Light>();l.type=LightType.Point;
            l.color=new Color(.05f,.70f,1f);l.range=5f;l.intensity=1.2f;
            // Pantallas de pared ilustradas. Las cuatro estaciones de juego siguen activas.
            float[] xs={-6.5f,-3.45f,3.45f,6.5f};
            string[] resources={"Screen_01_MENSAJES","Screen_02_PHISHING","Screen_03_IDENTIDAD","Screen_04_ACCESO"};
            string[] names={"MENSAJES","PHISHING","IDENTIDAD","ACCESO"};
            for(int i=0;i<4;i++)
            {
                Vector3 p=new Vector3(xs[i],2.57f,6.15f);
                Cube(parent,"Marco galería "+names[i],p,new Vector3(2.90f,1.80f,.15f),metal);
                Picture(parent,"Pantalla ilustrada "+names[i],"CiberEscapeScreens/"+resources[i],
                    p+new Vector3(0,0,-.095f),new Vector2(2.68f,1.59f),Quaternion.Euler(0,180,0));
                Cube(parent,"Luz sobre galería "+names[i],p+new Vector3(0,.96f,-.05f),
                    new Vector3(2.38f,.045f,.11f),i==1?gold:cyan);
            }
            // Publicidad corporativa y cartelería del vestíbulo.
            Sign(parent,"CIBERESCAPE 3D",new Vector3(0,4.75f,6.10f),.043f,new Color(.75f,.96f,1f));
            Sign(parent,"GUARDIANES DE LA RED",new Vector3(0,4.42f,6.10f),.026f,new Color(.27f,.96f,.99f));
            Sign(parent,"OTRAS SALAS · PRÓXIMAMENTE",new Vector3(0,3.70f,6.10f),.025f,new Color(.4f,.9f,.98f));
            // Vigas y tiras iluminadas que no bloquean el avatar.
            for(int i=0;i<5;i++)
            {
                float z=-5.5f+i*2.7f;
                Cube(parent,"Tira lateral izquierda "+i,new Vector3(-8.84f,.07f,z),
                    new Vector3(.08f,.035f,2.2f),cyan);
                Cube(parent,"Tira lateral derecha "+i,new Vector3(8.84f,.07f,z),
                    new Vector3(.08f,.035f,2.2f),cyan);
            }
            Debug.Log("[CiberEscape v1.0] Decoración 3D: pedestal SICAG y cuatro pantallas.");
        }
    }
}
