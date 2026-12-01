using UnityEngine;
using UnityEngine.SceneManagement;

namespace CiberEscape3D
{
    /// <summary>v1.0 Créditos separados para móvil/PC: panel legible, logo y regreso fijo.</summary>
    public class CyberCredits : MonoBehaviour
    {
        private Vector2 scroll;
        private Texture2D rincon, sicag;
        private static readonly Color Cyan=new Color(.22f,.93f,.98f);
        private void Awake()
        {
            rincon=Resources.Load<Texture2D>("CiberEscapeBrand/RinconGameDevs");
            sicag=Resources.Load<Texture2D>("CiberEscapeBrand/SICAGLogo");
        }
        private static GUIStyle Txt(int size,Color color,bool bold=false)
        {
            return new GUIStyle(GUI.skin.label)
            {fontSize=size,wordWrap=true,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,
             alignment=TextAnchor.UpperLeft,normal={textColor=color}};
        }
        private static void Bar(Rect area,Color color)
        {Color was=GUI.color;GUI.color=color;GUI.DrawTexture(area,Texture2D.whiteTexture);GUI.color=was;}
        private void OnGUI()
        {
            Matrix4x4 old=GUI.matrix;
            bool mobile=Application.isMobilePlatform;
            float scale=mobile?CyberMobileGUI.Scale():1f;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try
            {
                Rect safe=mobile?CyberMobileGUI.SafeRect(scale):new Rect(0,0,Screen.width,Screen.height);
                float w=Mathf.Min(mobile?520:800,safe.width-(mobile?12:36));
                float h=Mathf.Min(mobile?safe.height-8:790,safe.height-(mobile?8:24));
                float x=safe.x+(safe.width-w)/2,y=safe.y+(safe.height-h)/2;
                Bar(new Rect(x,y,w,h),new Color(.025f,.09f,.18f,.98f));
                GUI.Box(new Rect(x,y,w,h),"");
                float padding=mobile?14:28, footer=mobile?64:72;
                GUI.Label(new Rect(x+padding,y+10,w-2*padding,42),"CIBERESCAPE 3D · CRÉDITOS",Txt(mobile?27:32,Cyan,true));
                Bar(new Rect(x+padding,y+57,w-2*padding,3),Cyan);
                Rect vp=new Rect(x+padding,y+67,w-2*padding,h-footer-72);
                float logicalContentHeight=mobile?850:675;
                scroll=GUI.BeginScrollView(vp,scroll,new Rect(0,0,vp.width-16,logicalContentHeight));
                float cw=vp.width-21,cy=4;
                if(sicag!=null)
                {GUI.DrawTexture(new Rect(0,cy,68,68),sicag,ScaleMode.ScaleToFit,true);
                GUI.DrawTexture(new Rect(360,cy,95,95),rincon,ScaleMode.ScaleToFit,true);}
                GUI.Label(new Rect(78,cy+4,cw-80,30),"SICAG",Txt(mobile?25:28,Color.white,true));
                GUI.Label(new Rect(78,cy+35,cw-80,30),"Sistemas Informáticos Canarios",Txt(mobile?15:18,Color.white));
                GUI.Label(new Rect(78,cy+60,cw-80,28),"Compartiendo Tecnología...",Txt(mobile?16:19,Cyan,true));
                cy+=mobile?115:115;
                cy=Entry(cw,cy,"PROYECTO","Experiencia educativa original sobre convivencia digital y ciberseguridad.",mobile);
                cy=Entry(cw,cy,"TECNOLOGÍA","Unity 6.3 LTS · Netcode for GameObjects · Vuforia Engine (integración opcional).",mobile);
                cy=Entry(cw,cy,"INSPIRACIÓN","INCIBE – Internet Segura for Kids (IS4K). Proyecto independiente, no afiliado ni respaldado por INCIBE.",mobile);
                cy=Entry(cw,cy,"EQUIPO","José Carlos Almeida González",mobile);
                cy=Entry(cw,cy,"CENTRO","IES El Rincón",mobile);
                cy=Entry(cw,cy,"RESPONSABILIDAD","No guardar nombres, chats ni imágenes personales de menores durante las pruebas.",mobile);
                GUI.Label(new Rect(0,cy+3,cw,28),"RINCÓN GAME DEVS",Txt(mobile?20:23,Cyan,true));
                cy+=37;
                float size=mobile?175:220;
                if(rincon!=null)
                {
                    Bar(new Rect((cw-size)/2-16,cy+size-14,size+32,17),new Color(.02f,.66f,.98f,.45f));
                    GUI.DrawTexture(new Rect((cw-size)/2,cy,size,size),rincon,ScaleMode.ScaleToFit,true);
                }
                GUI.EndScrollView();
                float fy=y+h-footer+6;
                var action=new GUIStyle(GUI.skin.button)
                {fontSize=mobile?24:22,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
                if(GUI.Button(new Rect(x+padding,fy,w-2*padding,footer-16),"VOLVER AL MENÚ",action))
                    SceneManager.LoadScene("01_Menu");
            }
            finally{GUI.matrix=old;}
        }
        private static float Entry(float width,float y,string header,string description,bool mobile)
        {
            int sz=mobile?18:19;
            GUI.Label(new Rect(0,y,width,25),header,Txt(sz,Cyan,true));
            int lines=Mathf.Max(1,Mathf.CeilToInt(description.Length/ (mobile?34f:62f)));
            float dh=(mobile?23:25)*lines+13;
            GUI.Label(new Rect(0,y+25,width,dh),description,Txt(mobile?18:18,Color.white));
            return y+25+dh+8;
        }
    }
}
