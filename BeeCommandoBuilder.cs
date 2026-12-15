#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Menu: BEE Commando > Build Demo Scene
/// Nhập ảnh trong Assets/Art/Sprites, tạo prefab, dựng nền nhiều lớp và màn chơi,
/// gán sẵn mọi tham chiếu để bấm Play là chơi được.
/// </summary>
public static class BeeCommandoBuilder
{
    const string SpriteDir = "Assets/Art/Sprites";
    const string PrefabDir = "Assets/Prefabs";
    const string ScenePath = "Assets/Scenes/Level1.unity";

    static readonly Dictionary<string, Sprite> sp = new Dictionary<string, Sprite>();

    [MenuItem("BEE Commando/Build Demo Scene")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        if (!ImportSprites()) return;

        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Scenes");

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---------------------------------------------------------- Prefab
        GameObject playerBullet = SavePrefab(MakeBullet("PlayerBullet", "bullet_player"), "PlayerBullet");
        GameObject enemyBullet  = SavePrefab(MakeBullet("EnemyBullet", "bullet_enemy"), "EnemyBullet");
        GameObject bomb         = SavePrefab(MakeBomb(), "Bomb");

        GameObject pRapid  = SavePrefab(MakePickup("Pickup_Rapid",  PickupKind.Rapid,  "pickup_rapid"),  "Pickup_Rapid");
        GameObject pSpread = SavePrefab(MakePickup("Pickup_Spread", PickupKind.Spread, "pickup_spread"), "Pickup_Spread");
        GameObject pHealth = SavePrefab(MakePickup("Pickup_Health", PickupKind.Health, "pickup_health"), "Pickup_Health");
        GameObject pLife   = SavePrefab(MakePickup("Pickup_Life",   PickupKind.Life,   "pickup_life"),   "Pickup_Life");

        GameObject walker = MakeBee("Bee_Walker", BeeKind.Walker, new[] { "bee_walker_0", "bee_walker_1", "bee_walker_2" }, 8f,
                                    170f, new Vector2(1.3f, 1.0f), new Vector2(0f, -0.2f));
        EnemyBee w = walker.GetComponent<EnemyBee>();
        w.maxHp = 2; w.speed = 1.6f; w.score = 100; w.dropChance = 0.25f;
        w.drops = new[] { pRapid, pSpread, pHealth };
        walker = SavePrefab(walker, "Bee_Walker");

        GameObject shooter = MakeBee("Bee_Shooter", BeeKind.Shooter, new[] { "bee_shooter_0", "bee_shooter_1" }, 5f,
                                     160f, new Vector2(1.3f, 1.2f), new Vector2(0f, -0.15f));
        EnemyBee s = shooter.GetComponent<EnemyBee>();
        s.maxHp = 3; s.speed = 1.0f; s.score = 200; s.fireInterval = 2.2f; s.dropChance = 0.35f;
        s.bulletPrefab = enemyBullet;
        s.drops = new[] { pRapid, pSpread, pHealth };
        shooter = SavePrefab(shooter, "Bee_Shooter");

        GameObject bomber = MakeBee("Bee_Bomber", BeeKind.Bomber, new[] { "bee_bomber_0", "bee_bomber_1" }, 14f,
                                    170f, new Vector2(1.3f, 1.1f), new Vector2(0f, -0.2f));
        EnemyBee b = bomber.GetComponent<EnemyBee>();
        b.maxHp = 2; b.speed = 2.4f; b.score = 250; b.fireInterval = 1.6f; b.dropChance = 0.4f;
        b.bombPrefab = bomb;
        b.drops = new[] { pHealth, pLife, pSpread };
        bomber = SavePrefab(bomber, "Bee_Bomber");

        GameObject boss = MakeBee("Bee_Boss", BeeKind.Boss, new[] { "bee_boss_0", "bee_boss_1" }, 9f,
                                  64f, new Vector2(3.2f, 2.8f), new Vector2(0f, -0.3f));
        boss.GetComponent<SpriteRenderer>().sortingOrder = 3;
        EnemyBee bs = boss.GetComponent<EnemyBee>();
        bs.maxHp = 60; bs.speed = 2.5f; bs.score = 3000; bs.fireInterval = 1.4f;
        bs.bulletPrefab = enemyBullet;
        bs.bombPrefab = bomb;
        boss = SavePrefab(boss, "Bee_Boss");

        // ---------------------------------------------------------- Màn chơi
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.03f, 0.16f);
        camGo.transform.position = new Vector3(-16f, 1f, -10f);
        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<CameraFollow>();

        BuildBackground();
        BuildGround();

        float[] px = { -18f, -10f, 0f, 10f, 18f };
        for (int i = 0; i < px.Length; i++)
            MakePlatform("Platform" + i, new Vector2(px[i], -1.2f));

        MakeWall("WallLeft",  new Vector2(-25.5f, 0f));
        MakeWall("WallRight", new Vector2(25.5f, 0f));

        MakePlayer(playerBullet);

        new GameObject("GameManager").AddComponent<GameManager>();

        WaveSpawner spawner = new GameObject("WaveSpawner").AddComponent<WaveSpawner>();
        spawner.walkerPrefab = walker;
        spawner.shooterPrefab = shooter;
        spawner.bomberPrefab = bomber;
        spawner.bossPrefab = boss;

        UnlitPrefabs();

        // Prefab bom cần hình vụ nổ
        GameObject bombAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "/Bomb.prefab");
        if (bombAsset != null)
        {
            bombAsset.GetComponent<Bomb>().explosionSprite = sp["explosion"];
            EditorUtility.SetDirty(bombAsset);
        }

        Material unlit = UnlitMaterial();
        foreach (SpriteRenderer r in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            r.sharedMaterial = unlit;

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();

        Debug.Log("BEE Commando: đã dựng xong " + ScenePath + ". Bấm Play để chơi!");
    }

    // Dùng vật liệu không cần đèn để hình luôn sáng đúng màu, dù project là URP 2D hay Built-in
    static Material UnlitMaterial()
    {
        return AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
    }

    static void UnlitPrefabs()
    {
        Material m = UnlitMaterial();
        foreach (string path in Directory.GetFiles(PrefabDir, "*.prefab"))
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            foreach (SpriteRenderer r in root.GetComponentsInChildren<SpriteRenderer>(true))
                r.sharedMaterial = m;
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ================================================================ Nhập ảnh
    static bool ImportSprites()
    {
        string dir = Application.dataPath + "/Art/Sprites";
        if (!Directory.Exists(dir))
        {
            Debug.LogError("BEE Commando: thiếu thư mục " + SpriteDir + ". Hãy chép đủ thư mục Assets/Art từ file zip.");
            return false;
        }

        sp.Clear();
        foreach (string file in Directory.GetFiles(dir, "*.png"))
        {
            string name = Path.GetFileNameWithoutExtension(file);
            string path = SpriteDir + "/" + name + ".png";
            float ppu; bool bottom;
            Rules(name, out ppu, out bottom);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;

            ti.textureType = TextureImporterType.Sprite;
            TextureImporterSettings st = new TextureImporterSettings();
            ti.ReadTextureSettings(st);
            st.spriteMode = (int)SpriteImportMode.Single;
            st.spritePixelsPerUnit = ppu;
            st.spriteAlignment = (int)(bottom ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            st.spriteMeshType = SpriteMeshType.FullRect;
            st.filterMode = FilterMode.Bilinear;
            st.wrapMode = name == "ground_tile" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            st.mipmapEnabled = false;
            st.alphaIsTransparency = true;
            ti.SetTextureSettings(st);
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = 4096;
            ti.SaveAndReimport();

            sp[name] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        string[] required = { "player_idle", "player_run0", "bee_walker_0", "bee_boss_0", "bg_sky", "ground_tile", "platform" };
        foreach (string r in required)
        {
            if (!sp.ContainsKey(r) || sp[r] == null)
            {
                Debug.LogError("BEE Commando: không nạp được ảnh " + r + ".png trong " + SpriteDir);
                return false;
            }
        }
        return true;
    }

    // Số điểm ảnh trên một đơn vị thế giới và gốc xoay của từng nhóm ảnh
    static void Rules(string n, out float ppu, out bool bottom)
    {
        bottom = false;
        if (n.StartsWith("player_")) { ppu = 160f; bottom = true; }
        else if (n.StartsWith("bee_walker")) ppu = 170f;
        else if (n.StartsWith("bee_shooter")) ppu = 160f;
        else if (n.StartsWith("bee_bomber")) ppu = 170f;
        else if (n.StartsWith("bee_boss")) ppu = 64f;
        else if (n.StartsWith("bullet_")) ppu = 128f;
        else if (n == "bomb") ppu = 192f;
        else if (n == "explosion") ppu = 128f;
        else if (n == "fx_glow") ppu = 64f;
        else if (n.StartsWith("pickup_")) ppu = 160f;
        else if (n == "bg_sky") ppu = 40f;
        else if (n.StartsWith("bg_")) { ppu = 40f; bottom = true; }
        else if (n == "ground_tile") ppu = 128f;
        else if (n == "platform") ppu = 64f;
        else ppu = 100f;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    static GameObject SavePrefab(GameObject go, string name)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + "/" + name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    // ================================================================ Helper
    static SpriteRenderer Spr(string name, string sprite, int order, Transform parent, Vector3 pos)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp[sprite];
        sr.sortingOrder = order;
        return sr;
    }

    static Transform Layer(string name, float factor, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<ParallaxLayer>().factor = factor;
        return go.transform;
    }

    // ================================================================ Nền
    static void BuildBackground()
    {
        float gy = GameManager.GroundTop;
        Transform root = new GameObject("Background").transform;

        // Bầu trời đứng yên trên màn hình
        Transform sky = Layer("Sky", 1f, root);
        Spr("Sky", "bg_sky", -100, sky, new Vector3(0f, 1f, 0f));

        // Núi xa, rừng, bụi cây: trượt chậm hơn mặt đất để tạo chiều sâu
        Transform mountains = Layer("Mountains", 0.8f, root);
        Spr("Mountains", "bg_mountains", -90, mountains, new Vector3(0f, gy - 0.2f, 0f));

        Transform jungle = Layer("Jungle", 0.5f, root);
        Spr("Jungle", "bg_jungle", -80, jungle, new Vector3(0f, gy - 0.1f, 0f));

        Transform foliage = Layer("Foliage", 0.15f, root);
        Spr("Foliage", "bg_foliage", -5, foliage, new Vector3(0f, gy - 0.02f, 0f));

        // Đom đóm
        System.Random rnd = new System.Random(3);
        Transform flies = Layer("Fireflies", 0.12f, root);
        for (int i = 0; i < 22; i++)
        {
            float x = (float)(rnd.NextDouble() * 50 - 25);
            float y = gy + 0.7f + (float)(rnd.NextDouble() * 3.2);
            SpriteRenderer sr = Spr("Firefly", "fx_glow", -3, flies, new Vector3(x, y, 0f));
            sr.color = new Color(1f, 0.92f, 0.5f, 0.9f);
            sr.transform.localScale = Vector3.one * 0.45f;
            sr.gameObject.AddComponent<Firefly>();
        }
    }

    static void BuildGround()
    {
        float gy = GameManager.GroundTop;
        GameObject ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0f, gy - 1f, 0f);
        SpriteRenderer sr = ground.AddComponent<SpriteRenderer>();
        sr.sprite = sp["ground_tile"];
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(60f, 2f);
        sr.sortingOrder = -1;
        BoxCollider2D col = ground.AddComponent<BoxCollider2D>();
        col.size = new Vector2(60f, 2f);
        col.offset = Vector2.zero;
        ground.AddComponent<Ground>();
    }

    static void MakePlatform(string name, Vector2 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp["platform"];
        sr.sortingOrder = 0;
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(4.9f, 0.7f);
        col.offset = Vector2.zero;
        go.AddComponent<Ground>();
    }

    static void MakeWall(string name, Vector2 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 30f);
    }

    // ================================================================ Đạn, bom, vật phẩm
    static GameObject MakeBullet(string name, string sprite)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp[sprite];
        sr.sortingOrder = 6;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.12f;

        go.AddComponent<Bullet>();
        return go;
    }

    static GameObject MakeBomb()
    {
        GameObject go = new GameObject("Bomb");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp["bomb"];
        sr.sortingOrder = 6;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 1.5f;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.2f;

        go.AddComponent<Bomb>();
        return go;
    }

    static GameObject MakePickup(string name, PickupKind kind, string sprite)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp[sprite];
        sr.sortingOrder = 3;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.7f, 0.7f);

        go.AddComponent<Pickup>().kind = kind;
        return go;
    }

    // ================================================================ Quái và người chơi
    static GameObject MakeBee(string name, BeeKind kind, string[] frames, float fps, float ppu, Vector2 colSize, Vector2 colOffset)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp[frames[0]];
        sr.sortingOrder = 2;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = colSize;
        col.offset = colOffset;

        EnemyBee bee = go.AddComponent<EnemyBee>();
        bee.kind = kind;
        bee.groundOffset = (128f / ppu) * 0.97f;   // ảnh cao 256px, chân nằm sát đáy ảnh

        SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
        anim.frames = new Sprite[frames.Length];
        for (int i = 0; i < frames.Length; i++) anim.frames[i] = sp[frames[i]];
        anim.fps = fps;
        return go;
    }

    static void MakePlayer(GameObject bulletPrefab)
    {
        GameObject go = new GameObject("Player");
        go.tag = "Player";
        go.transform.position = new Vector3(-20f, -2f, 0f);

        go.AddComponent<Rigidbody2D>();
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 1.6f);

        PlayerController pc = go.AddComponent<PlayerController>();
        pc.bulletPrefab = bulletPrefab;

        // Hình ảnh nằm trong object con, gốc xoay ở chân nên đặt thấp hơn tâm 0.8
        GameObject vis = new GameObject("Visual");
        vis.transform.SetParent(go.transform, false);
        vis.transform.localPosition = new Vector3(0f, -0.8f, 0f);
        SpriteRenderer sr = vis.AddComponent<SpriteRenderer>();
        sr.sprite = sp["player_idle"];
        sr.sortingOrder = 5;

        PlayerVisual pv = vis.AddComponent<PlayerVisual>();
        pv.idle = sp["player_idle"];
        pv.jump = sp["player_jump"];
        pv.up = sp["player_up"];
        pv.diag = sp["player_diag"];
        pv.crouch = sp["player_crouch"];
        pv.run = new[] { sp["player_run0"], sp["player_run1"], sp["player_run2"], sp["player_run3"] };
    }
}
#endif
