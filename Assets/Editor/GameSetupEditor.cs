using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using Steppe;

public static class GameSetupEditor
{
    const string Menu = "Tools/Shadow of the Steppe/";
    static readonly string[] Scenes = { "Bootstrap","MainMenu","CharacterSelection","ArenaSelection","Battle","Training","Story","Shop" };

    [MenuItem(Menu+"Setup Game")]
    public static void Setup()
    {
        foreach (var dir in new[]{"Resources/Actors","ScriptableObjects/Characters","Scenes","Resources/Fonts",
            "Resources/Art","Resources/Music","Tests/EditMode","Tests/PlayMode"})
            Directory.CreateDirectory("Assets/"+dir);
        AssetDatabase.Refresh();
        if (!AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/Fonts/Steppe.ttf"))
            throw new InvalidOperationException("Missing Steppe.ttf");
        if (!File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
        {
            const string package = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMPro.TMP_Text).Assembly);
            string file = info == null ? package : Directory.GetFiles(info.resolvedPath,"TMP Essential Resources.unitypackage", SearchOption.AllDirectories).FirstOrDefault();
            if (!string.IsNullOrEmpty(file) && File.Exists(file)) AssetDatabase.ImportPackage(file,false);
            else Debug.LogWarning("Use Window > TextMeshPro > Import TMP Essential Resources before Play.");
        }
        const string config = "Assets/Resources/Combat.asset";
        if (!File.Exists(config)) AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<CombatConfig>(),config);
        foreach (var stats in FighterStats.Defaults()) Actor(stats);
        var build = EditorBuildSettings.scenes.ToList();
        foreach (string name in Scenes)
        {
            string path = "Assets/Scenes/"+name+".unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                var root = new GameObject("Steppe",typeof(GameManager));
                SceneManager.MoveGameObjectToScene(root,scene);
                var ground = root.AddComponent<BoxCollider2D>();
                ground.size = new Vector2(1280,40);
                ground.offset = new Vector2(640,-20);
                root.GetComponent<GameManager>().view = GameManager.CameraFor(root.transform);
                EditorSceneManager.SaveScene(scene,path);
                EditorSceneManager.CloseScene(scene,true);
            }
            if (!build.Any(s => s.path==path)) build.Add(new EditorBuildSettingsScene(path,true));
        }
        EditorBuildSettings.scenes = build.ToArray();
        AssetDatabase.SaveAssets();
        ValidateGame();
        Debug.Log("Steppe setup complete. Open Assets/Scenes/Bootstrap.unity.");
    }

    [MenuItem(Menu+"Validate Game")]
    public static void ValidateGame()
    {
        var enabled=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        if (enabled.FirstOrDefault()!="Assets/Scenes/Bootstrap.unity")
            throw new InvalidOperationException("Enable Bootstrap first in the build scene list.");
        foreach (var scene in Scenes)
        {
            var file="Assets/Scenes/"+scene+".unity";
            if (!enabled.Contains(file) || !AssetDatabase.LoadAssetAtPath<SceneAsset>(file))
                throw new InvalidOperationException("Missing or disabled scene: "+file);
        }
        var combat=Resources.Load<CombatConfig>("Combat");
        if (!combat || combat.rules==null || combat.rules.maxEnergy<=0)
            throw new InvalidOperationException("Check Resources/Combat.asset.");
        foreach (var move in new[]{Move.Light,Move.Heavy,Move.Kick,Move.Special,Move.Ultimate})
        {
            var attack=combat.rules.Get(move);
            if (attack.start<0 || attack.active<1 || attack.recovery<0 || attack.reach<=0 ||
                attack.top<=attack.bottom || attack.damage<0 || combat.rules.Cost(move)<0)
                throw new InvalidOperationException("Invalid attack: "+move);
        }
        void RequireArt(string name)
        {
            if (!Resources.Load<Texture2D>("Art/"+name))
                throw new InvalidOperationException("Missing Resources/Art/"+name+".png");
        }
        foreach (var stat in FighterStats.Defaults())
        {
            var prefab=Resources.Load<GameObject>("Actors/"+stat.id);
            var actor=prefab ? prefab.GetComponent<FighterBody>() : null;
            var body=actor ? actor.GetComponent<Rigidbody2D>() : null;
            if (!actor || !body || body.bodyType!=RigidbodyType2D.Kinematic || !actor.hurtbox ||
                !actor.hitbox || !actor.hitbox.isTrigger || actor.hurtbox.isTrigger || !actor.character ||
                actor.character.stats==null || !actor.character.stats.Valid || actor.character.stats.id!=stat.id)
                throw new InvalidOperationException("Check actor, colliders and character data: "+stat.id);
            RequireArt(stat.id);
            RequireArt("Cast"+stat.id);
            RequireArt("Ultimate"+stat.id);
            if (stat.id!="KharSuld") RequireArt("Hero"+stat.id);
            if (stat.id=="KharSuld") continue;
            RequireArt("Weapon"+stat.id);
            RequireArt("Armor"+stat.id);
        }
        for (int i=0;i<5;i++) RequireArt("Arena"+i);
        RequireArt("Khee"); RequireArt("Arc"); RequireArt("Glow");
        if (!Resources.Load<Font>("Fonts/Steppe"))
            throw new InvalidOperationException("Missing Steppe font.");
        Debug.Log("Steppe game data validated.");
    }

    [MenuItem(Menu+"Build Windows x64")]
    public static void BuildWindows()
    {
        const BuildTarget target=BuildTarget.StandaloneWindows64;
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))
            throw new InvalidOperationException("Install Windows Build Support for this Unity Editor.");
        ValidateGame();
        if (!File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
            throw new InvalidOperationException("Run Setup Game and wait for TMP Essential Resources to import.");
        string folder="Builds/Windows-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");
        if (Directory.Exists(folder)) throw new IOException("Build folder already exists: "+folder);
        Directory.CreateDirectory(folder);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            locationPathName=folder+"/ShadowOfTheSteppe.exe",target=target,options=BuildOptions.None
        });
        if (report.summary.result!=BuildResult.Succeeded)
            throw new InvalidOperationException("Windows build failed: "+report.summary.result);
        Debug.Log("Windows build: "+report.summary.outputPath);
    }

    static void Actor(FighterStats stats)
    {
        string data = "Assets/ScriptableObjects/Characters/"+stats.id+".asset";
        string file = "Assets/Resources/Actors/"+stats.id+".prefab";
        if (!File.Exists(data))
        {
            var asset = ScriptableObject.CreateInstance<CharacterData>();
            asset.stats = stats;
            AssetDatabase.CreateAsset(asset,data);
        }
        if (!File.Exists(file))
        {
            var go = new GameObject(stats.id);
            try
            {
                var fighter = go.AddComponent<FighterBody>();
                var body = go.GetComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.useFullKinematicContacts = true;
                body.freezeRotation = true;
                fighter.hurtbox = go.AddComponent<BoxCollider2D>();
                fighter.hurtbox.size = new Vector2(72,196);
                fighter.hurtbox.offset = new Vector2(0,98);
                fighter.hitbox = go.AddComponent<BoxCollider2D>();
                fighter.hitbox.isTrigger = true;
                fighter.hitbox.enabled = false;
                fighter.character = AssetDatabase.LoadAssetAtPath<CharacterData>(data);
                PrefabUtility.SaveAsPrefabAsset(go,file);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(file);
        var actor = prefab ? prefab.GetComponent<FighterBody>() : null;
        if (!actor || !actor.hurtbox || !actor.hitbox || !actor.character || actor.character.stats==null || !actor.character.stats.Valid)
            throw new InvalidOperationException("Check Inspector links on "+file);
    }
}
