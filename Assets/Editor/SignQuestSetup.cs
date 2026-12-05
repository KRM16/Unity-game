using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SignQuest;

/// <summary>
/// Editor menu: SignQuest > Setup Everything generates the pixel art, then builds the
/// meadow stage, audio and game objects inside Assets/Scenes/SignQuest.unity.
/// Safe to run again: it rebuilds the generated objects from scratch.
/// </summary>
public static class SignQuestSetup
{
    const string ScenePath = "Assets/Scenes/SignQuest.unity";
    const string ArtRoot = "Assets/Resources/Art";

    [MenuItem("SignQuest/Setup Everything (Art + Scene)")]
    public static void SetupAll()
    {
        GenerateArt();
        BuildScene();
    }

    [MenuItem("SignQuest/1 - Generate Art")]
    public static void GenerateArt()
    {
        if (AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.DeleteAsset("Assets/Art");
        if (AssetDatabase.IsValidFolder(ArtRoot)) AssetDatabase.DeleteAsset(ArtRoot);

        string msg = PixelArtGenerator.GenerateAll();

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        // SignDatabase loads sprites with Resources.Load("Art/..."), so they must live under Resources.
        string err = AssetDatabase.MoveAsset("Assets/Art", ArtRoot);
        if (!string.IsNullOrEmpty(err))
        {
            Debug.LogError("SignQuest: could not move art into Resources: " + err);
            return;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SignQuest: " + msg + " (moved to " + ArtRoot + ")");
    }

    static Sprite Load(string rel)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot + "/" + rel + ".png");
    }

    static SpriteRenderer Sr(string name, Transform parent, Sprite sprite, Vector3 pos, int order,
        Color? color = null, Vector3? scale = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        if (scale.HasValue) go.transform.localScale = scale.Value;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        if (color.HasValue) sr.color = color.Value;
        return sr;
    }

    [MenuItem("SignQuest/2 - Build Scene")]
    public static void BuildScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (Load("HeroIdle") == null) GenerateArt();
        if (Load("HeroIdle") == null)
        {
            Debug.LogError("SignQuest: art is missing, scene was not built.");
            return;
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        foreach (string n in new[] { "MeadowStage", "SignQuestGame", "Audio" })
        {
            var old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }

        Sprite heroIdle = Load("HeroIdle");
        Sprite heroHop = Load("HeroHop");
        Sprite grass = Load("GrassTile");
        Sprite path = Load("PathTile");
        Sprite tree = Load("Tree");
        Sprite cloud = Load("Cloud");
        Sprite signpost = Load("Signpost");
        Sprite white = Load("WhitePixel");

        var root = new GameObject("MeadowStage").transform;

        // --- Sky bands (the camera background is SkyTop) ---
        Color32 skyBlend = Color32.Lerp(Palette.SkyTop, Palette.SkyMid, 0.5f);
        Sr("SkyBlend", root, white, new Vector3(0f, 2.75f, 0f), -20, skyBlend, new Vector3(90f, 10f, 1f));
        Sr("SkyMid", root, white, new Vector3(0f, -1.75f, 0f), -19, Palette.SkyMid, new Vector3(90f, 26f, 1f));

        // --- Stepped hills ---
        float[] hillHeights = { 1.5f, 2.0f, 1.25f, 1.75f, 2.25f, 1.5f, 1.0f, 1.75f, 2.0f, 1.25f };
        for (int i = 0; i < hillHeights.Length; i++)
        {
            float h = hillHeights[i];
            float x = -9f + i * 2f;
            Sr("Hill" + i, root, white, new Vector3(x, -4f + h / 2f, 0f), -15, Palette.HillBack,
                new Vector3(2f / 0.25f, h / 0.25f, 1f));
        }

        // --- Ground ---
        for (int x = -10; x <= 10; x++)
        {
            bool onPath = x >= -7 && x <= 7;
            Sr("Ground" + x, root, onPath ? path : grass, new Vector3(x, -4.5f, 0f), 0);
            Sr("Under" + x, root, grass, new Vector3(x, -5.5f, 0f), 0);
        }

        // --- Trees (also used as parallax scenery) ---
        float[] treeX = { -9f, -4.2f, 2.8f, 5.6f, 8.6f };
        var trees = new List<Transform>();
        for (int i = 0; i < treeX.Length; i++)
            trees.Add(Sr("Tree" + i, root, tree, new Vector3(treeX[i], -3f, 0f), 2).transform);

        // --- Signposts at the quiz milestones ---
        var posts = new List<Transform>();
        for (int step = 2; step <= 10; step += 2)
        {
            float x = Mathf.Lerp(-6.5f, 6.5f, step / 10f);
            posts.Add(Sr("Signpost" + step, root, signpost, new Vector3(x, -3.25f, 0f), 3).transform);
        }

        // --- Clouds ---
        Vector2[] cloudPos = { new Vector2(-8f, 3.2f), new Vector2(-3f, 4.2f), new Vector2(2f, 2.6f), new Vector2(7f, 3.8f), new Vector2(10f, 2.9f) };
        var clouds = new List<Transform>();
        for (int i = 0; i < cloudPos.Length; i++)
            clouds.Add(Sr("Cloud" + i, root, cloud, new Vector3(cloudPos[i].x, cloudPos[i].y, 0f), -10).transform);

        // --- Hero ---
        var hero = Sr("Hero", root, heroIdle, new Vector3(-6.5f, -3.3f, 0f), 10);

        // --- Confetti ---
        var psGo = new GameObject("Confetti");
        psGo.transform.SetParent(root, false);
        psGo.transform.position = new Vector3(0f, -2f, 0f);
        var ps = psGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1.2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
        main.gravityModifier = 1.4f;
        main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.AccentGold, (Color)Palette.SuccessMint);
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 35f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var psr = psGo.GetComponent<ParticleSystemRenderer>();
        psr.material = GetConfettiMaterial();
        psr.sortingOrder = 20;
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // --- Backdrop component ---
        var backdrop = root.gameObject.AddComponent<MeadowBackdrop>();
        backdrop.Clouds = clouds.ToArray();
        backdrop.ParallaxScenery = trees.ToArray();
        backdrop.HeroTransform = hero.transform;
        backdrop.HeroRenderer = hero;
        backdrop.HeroIdleSprite = heroIdle;
        backdrop.HeroHopSprite = heroHop;
        backdrop.Signposts = posts.ToArray();
        backdrop.ConfettiParticles = ps;

        // --- Audio + game ---
        new GameObject("Audio").AddComponent<AudioSynth>();
        var game = new GameObject("SignQuestGame").AddComponent<SignQuestGame>();
        game.Backdrop = backdrop;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("SignQuest: scene built and saved. Press Play!");
    }

    static Material GetConfettiMaterial()
    {
        const string matPath = "Assets/Materials/ConfettiMat.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (m == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
                AssetDatabase.CreateFolder("Assets", "Materials");
            m = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(m, matPath);
        }
        m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtRoot + "/StarParticle.png");
        EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssets();
        return m;
    }
}
