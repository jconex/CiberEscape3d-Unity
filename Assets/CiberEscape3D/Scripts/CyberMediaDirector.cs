using UnityEngine;
using UnityEngine.Video;

namespace CiberEscape3D
{
    // Banda sonora propia de suspense, en bucle. La reproduccion es local para cada jugador.
    public class CyberMediaDirector : MonoBehaviour
    {
        public static CyberMediaDirector Instance;
        public AudioClip ambient, correct, incorrect, detected;
        public VideoClip video;
        [Range(0f,1f)] public float musicVolume = .22f;
        public bool startMusic = true;
        public bool MusicEnabled { get { return background != null && !background.mute; } }
        private AudioSource fx, background;
        private CyberSession observed;

        private void Awake() { Instance = this; }
        private void Start()
        {
            background = gameObject.AddComponent<AudioSource>();
            background.clip = ambient;
            background.loop = true;
            background.playOnAwake = false;
            background.spatialBlend = 0; // banda sonora 2D, siempre se oye
            background.volume = musicVolume;
            background.mute = PlayerPrefs.GetInt("CiberEscape_MusicMuted", startMusic ? 0 : 1) == 1;
            if (background.clip != null) background.Play();
            fx = gameObject.AddComponent<AudioSource>();
            fx.spatialBlend = 0;
            fx.volume = .55f;
            if (video != null)
            {
                var screen = GameObject.CreatePrimitive(PrimitiveType.Quad);
                screen.name = "Pantalla_educativa_video";
                screen.transform.position = new Vector3(8.28f, 2.65f, -.3f);
                screen.transform.rotation = Quaternion.Euler(0, -90, 0);
                screen.transform.localScale = new Vector3(3.2f, 1.8f, 1);
                var r = screen.GetComponent<Renderer>();
                var mat = new Material(Shader.Find("Unlit/Texture")); r.material = mat;
                var tex = new RenderTexture(512, 288, 16); tex.Create(); mat.mainTexture = tex;
                var vp = screen.AddComponent<VideoPlayer>(); vp.source = VideoSource.VideoClip;
                vp.clip = video; vp.renderMode = VideoRenderMode.RenderTexture; vp.targetTexture = tex;
                vp.isLooping = true; vp.playOnAwake = true; vp.audioOutputMode = VideoAudioOutputMode.None;
                vp.Play();
            }
        }
        public void ToggleMusic()
        {
            if (background == null) return;
            background.mute = !background.mute;
            PlayerPrefs.SetInt("CiberEscape_MusicMuted", background.mute ? 1 : 0);
            PlayerPrefs.Save();
        }
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (background != null) background.volume = musicVolume;
        }
        private void Update()
        {
            if (observed == null && CyberSession.Instance != null && CyberSession.Instance.IsSpawned)
            {
                observed = CyberSession.Instance;
                observed.Solved.OnValueChanged += OnProgress;
            }
        }
        private void OnDestroy()
        {
            if (observed != null) observed.Solved.OnValueChanged -= OnProgress;
            if (Instance == this) Instance = null;
        }
        private void OnProgress(int previous, int current) { Feedback(true); }
        public void Feedback(bool ok)
        {
            AudioClip clip = ok ? correct : incorrect;
            if (fx != null && clip != null) fx.PlayOneShot(clip);
        }
    }
}
