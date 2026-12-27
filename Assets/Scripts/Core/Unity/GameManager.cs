using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static Steppe.CanvasKit;

namespace Steppe
{
    // Each scene owns its views and scene objects. Only plain data travels between scenes.
    public sealed partial class GameManager : MonoBehaviour
    {
        public Camera view;
        static GameState run=new GameState();
        static SaveManager saves;
        static PlayerProgress player;
        static GameSettings Settings=>player.settings;
        static bool mn=>Settings.mongolian;
        static int[] keys=>Settings.bindings;
        TMPro.TMP_Text saveWarning;
        readonly PlayerInputHandler p1=new PlayerInputHandler(),p2=new PlayerInputHandler();
        readonly FighterStats[] fighters=FighterStats.Defaults();
        RectTransform root,panel;
        CanvasGroup curtain;
        AudioManager sound;
        ArenaView arena;
        MenuList menu;
        FighterAnimation preview;
        GameObject previewObject;
        BattleManager match;
        FighterBody left,right;
        BattleUI hud;
        EnemyAI bot;
        ImpactEffects effects;
        bool paused,leaving,finished;
        float transition;
        string destination;
        int slowFrame;
        string T(string mongolian,string english)=>mn ? mongolian : english;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession()
        {
            run=new GameState();
            saves=null;
            player=null;
        }

        void LoadProfile()
        {
            if (player!=null) return;
            saves=new SaveManager(Application.persistentDataPath,p=>JsonUtility.ToJson(p,true),
                json=>JsonUtility.FromJson<PlayerProgress>(json));
            player=saves.Load(PlayerInputHandler.DefaultKeys());
            if (!Settings.ValidBindings(PlayerInputHandler.Allowed))
            {
                Settings.bindings=PlayerInputHandler.DefaultKeys();
                Save();
            }
            if (!Application.isEditor && Screen.fullScreen!=Settings.fullscreen)
                Screen.fullScreen=Settings.fullscreen;
        }

        void Save()
        {
            if (!saves.Save(player)) Debug.LogWarning(saves.Error);
            if (root) SaveStatus();
        }

        void SaveStatus()
        {
            if (!saveWarning) saveWarning=Text(root,"",640,706,1240,15,Gold);
            saveWarning.text=saves.Error!=null ? T("Хадгалж чадсангүй. Ахиц зөвхөн энэ удаад үлдэнэ.",
                "Saving unavailable. Progress is temporary.") :
                gameObject.scene.name!="Bootstrap" ? "" :
                saves.Recovered ? T("Нөөцөөс сэргээв.","Restored from backup.") :
                saves.NewAfterCorruption ? T("Гэмтсэн файлуудыг үлдээж шинээр эхэллээ.","Damaged saves preserved. New profile created.") : "";
            saveWarning.transform.SetAsLastSibling();
        }

        public static Camera CameraFor(Transform parent)
        {
            var camera = new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            camera.transform.SetParent(parent,false);
            camera.transform.localPosition = new Vector3(640,210,-10);
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 360;
            return camera;
        }

        void Start()
        {
            LoadProfile();
            Application.targetFrameRate=60;
            Time.fixedDeltaTime=1f/60;
            if (!view) view=CameraFor(transform);
            root=ScreenRoot(transform);
            curtain=root.gameObject.AddComponent<CanvasGroup>();
            curtain.alpha=0;
            var scene=gameObject.scene.name;
            if(scene=="Bootstrap" || scene=="MainMenu") run=new GameState();
            if(scene=="Training") run.Mode=Mode.Training;
            if(scene=="Battle" && run.Training) run.Mode=Mode.Duel;
            for(int i=0;i<fighters.Length;i++)
            {
                var actor=Resources.Load<GameObject>("Actors/"+fighters[i].id).GetComponent<FighterBody>();
                fighters[i]=actor.character.stats;
            }
            sound=gameObject.AddComponent<AudioManager>();
            sound.Init(run.Arena,Settings.effects/10f,Settings.music/10f);
            arena=new ArenaView(root,run.Arena,sound);
            switch(scene)
            {
                case "Battle":
                case "Training": BeginBattle(); break;
                case "CharacterSelection": SelectFighter(false); break;
                case "ArenaSelection": SelectArena(); break;
                case "Story": StoryPage(); break;
                case "Shop": ShopPage(); break;
                default: Home(); break;
            }
            SaveStatus();
        }
        void Load(string scene)
        {
            if(leaving) return;
            destination=scene;
            leaving=true;
        }
        void ExitMatch()
        {
            run=new GameState();
            Load("MainMenu");
        }
        void Preview(int index,bool equipped=false,int weapon=-1,int armor=-1)
        {
            if(previewObject) Destroy(previewObject);
            var container=Rect(root,"Champion",640,360,1280,720);
            container.SetSiblingIndex(panel.GetSiblingIndex());
            previewObject=container.gameObject;
            preview=new FighterAnimation(container,fighters[index].id,-1,1.87f,null,
                weapon>=0 ? weapon : equipped ? player.weapon : 0,
                armor>=0 ? armor : equipped ? player.armor : 0);
        }
        void OnApplicationFocus(bool focus)
        {
            if(!focus && match!=null && !finished && !paused) Pause();
        }
        void Update()
        {
            float dt=Time.unscaledDeltaTime;
            transition=Mathf.MoveTowards(transition,leaving ? 0 : 1,dt*5);
            curtain.alpha=transition;
            if(leaving)
            {
                if(transition<=0) SceneManager.LoadScene(destination);
                return;
            }
            var k=Keyboard.current;
            if (captureAction>=0) { CaptureKey(k); return; }
            if(match!=null)
            {
                if(match.Round.State==Phase.Result && !finished) { Finish(); return; }
                if(k!=null)
                {
                    if(k.rKey.wasPressedThisFrame) { Restart(); return; }
                    if(!finished && (k.pKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame))
                    {
                        if(paused) Resume(); else Pause();
                        return;
                    }
                }
                if(!paused && !finished && match.Round.State==Phase.Fighting)
                {
                    p1.Poll(keys,0);
                    if(run.Local) p2.Poll(keys,10);
                }
            }
            menu?.Tick();
        }
        // Draw after all fixed steps for this display frame. Input and hitboxes stay on their own clock.
        void LateUpdate()
        {
            if(leaving || paused) return;
            float dt=Time.unscaledDeltaTime;
            arena.Animate(dt,match==null ? 640+168*Mathf.Sin(Time.time*.35f) :
                (match.A.X+match.B.X)*.5f,Settings.flash);
            preview?.Idle(890,578);
            if(match==null) return;
            float blend=Mathf.Clamp01((float)((Time.timeAsDouble-Time.fixedTimeAsDouble)/Time.fixedDeltaTime));
            hud.Draw(match,dt,blend);
            effects.Animate(dt);
        }
    }
}
