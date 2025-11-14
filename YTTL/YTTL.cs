using BepInEx;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;

namespace YTTL
{
    [BepInPlugin("ru.MxyfellKek.YTTL", "YOU'RE TAKING TOO LONG", "1.0")]
    public class YTTL : BaseUnityPlugin
    {
        public static YTTL Instance { get; private set; }
        private GameObject tikva;
        private AssetBundle _bundle;
        private Font _font;
        private bool TimerScene;
        private float Timer = 0;
        private string displayText = "";
        private string fullText = "YOU'RE TAKING TOO LONG";
        private bool isAnimating = false;
        private AudioSource plrNewAud;
        private GameObject plr;
        private Vector3 SpawnPos;
        private Dictionary<string, float> sceneTimers = new Dictionary<string, float>
        {
           { "nivel0", 35f },
           { "nivel2", 135f },
           { "tutorial", 27f },
           { "nivel1", 125f },
           { "SAMuel", 60f },
           { "SAMson", 10f },
           { "SAMmy", 155f },
           { "SAManta", 125f },
           { "nivel8", 36f },
           { "PlataformasEncoger", 45f },
           { "Bosque", 135f },
           { "nivel6", 80f },
           { "Fabrica", 37f },
           { "laberintoQR", 60f },
           { "NivelLucesEncender", 60f },
           { "nivel4", 170f },
           { "IslaNivel3", 175f },
           { "IslaNivel2", 155f },
           { "IslaNivel1", 35f },
        };
        void OnGUI()
        {
            GUIStyle phrase = new GUIStyle(GUI.skin.label)
            {
                fontSize = 60,
                alignment = TextAnchor.MiddleCenter,
                font = _font
            };
            GUI.Label(new Rect(Screen.width / 2 - 500, 50, 1000, 150), displayText, phrase);
        }
        private void Awake()
        {
            Instance = this;
            LoadBundle();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InitializeScene(scene.name);
        }

        private void InitializeScene(string sceneName)
        {
            if (sceneTimers.ContainsKey(sceneName))
            {
                plr = GameObject.FindWithTag("Player");
                plrNewAud = plr.AddComponent<AudioSource>();
                plrNewAud.clip = LoadFromBundle<AudioClip>("PHRASE");
                _font = LoadFromBundle<Font>("VCR");

                TimerScene = true;
                Timer = sceneTimers[sceneName];
                displayText = "";
                isAnimating = false;

                if (tikva != null)
                {
                    Destroy(tikva);
                    tikva = null;
                }
            }
            else
            {
                TimerScene = false;
            }
        }
        void Update()
        {
            if (TimerScene && Timer > 0)
            {
                Timer -= Time.deltaTime;
                if (Timer == 5)
                {
                    SetSpawn();
                }
                if (Timer <= 0)
                {
                    StartCoroutine(YTTL_anim());
                    Timer = 0;
                }
            }
        }
        private void LoadBundle()
        {
            string pluginPath = Path.GetDirectoryName(typeof(YTTL).Assembly.Location);
            string bundlePath = Path.Combine(pluginPath, "yttl");
            if (File.Exists(bundlePath))
                _bundle = AssetBundle.LoadFromFile(bundlePath);
        }
        private T LoadFromBundle<T>(string assetName) where T : UnityEngine.Object
        {
            return _bundle.LoadAsset<T>(assetName);
        }
        IEnumerator YTTL_anim()
        {
            FirstPersonController fps = plr.GetComponent<FirstPersonController>();
            plrNewAud.Play();
            yield return new WaitForSeconds(0.18f);
            fps.enabled = false;
            isAnimating = true;
            displayText = "";
            GameObject tikvaPref = LoadFromBundle<GameObject>("FOG");
            tikva = Instantiate(tikvaPref);
            tikva.AddComponent<LookTo>();
            SpriteRenderer renderer = tikva.GetComponent<SpriteRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            tikva.transform.position = SpawnPos;
            Camera.main.transform.LookAt(tikva.transform.position);
            string[] words = fullText.Split(' ');
            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(displayText))
                {
                    displayText += " ";
                }
                displayText += word;

                yield return new WaitForSeconds(0.4f);
            }
            yield return new WaitForSeconds(1f);
            fps.enabled = true;
            displayText = "";
            tikva.AddComponent<YTTLai>();
            Destroy(tikva.GetComponent<LookTo>());
            isAnimating = false;
        }
        void SetSpawn()
        {
            SpawnPos = plr.transform.position;
        }
        public void Reset()
        {
            string currentScene = SceneManager.GetActiveScene().name;

            if (sceneTimers.ContainsKey(currentScene))
            {
                InitializeScene(currentScene);

            }
        }
    }
}
