using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using System.IO;

/// <summary>
/// 自动设置坦克大战项目
/// 使用方法：Unity菜单 → 坦克大战 → 一键设置项目
/// </summary>
public class AutoSetup : EditorWindow
{
    [MenuItem("坦克大战/一键设置项目")]
    public static void Setup()
    {
        if (EditorUtility.DisplayDialog("坦克大战 - 自动设置",
            "将自动创建:\n• Tags\n• Prefabs\n• UI\n• 场景配置\n\n是否继续?", "开始", "取消"))
        {
            CreateTags();
            CreateFolders();
            CreateSprites();
            CreatePrefabs();
            CreateUI();
            SetupScene();
            EditorUtility.DisplayDialog("完成", "项目设置完成!\n\n下一步:\n1. 安装微信小游戏SDK\n2. 菜单: 微信小游戏 → 导出", "确定");
        }
    }

    static void CreateTags()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        string[] tags = { "Player", "Enemy", "Wall", "Bullet", "Base", "Item" };
        foreach (string tag in tags)
        {
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) { found = true; break; }
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            }
        }
        tagManager.ApplyModifiedProperties();
        Debug.Log("Tags 创建完成");
    }

    static void CreateFolders()
    {
        string[] folders = { "Prefabs", "Sprites", "Scenes" };
        foreach (string f in folders)
            if (!AssetDatabase.IsValidFolder("Assets/" + f))
                AssetDatabase.CreateFolder("Assets", f);
        AssetDatabase.Refresh();
    }

    static void CreateSprites()
    {
        CreateSquareSprite();
        CreateCircleSprite();
    }

    static Sprite CreateSquareSprite()
    {
        string path = "Assets/Sprites/Square.png";
        if (!File.Exists(path))
        {
            Texture2D tex = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.Refresh();
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.Sprite; imp.spritePixelsPerUnit = 32; imp.SaveAndReimport(); }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Sprite CreateCircleSprite()
    {
        string path = "Assets/Sprites/Circle.png";
        if (!File.Exists(path))
        {
            int size = 32;
            Texture2D tex = new Texture2D(size, size);
            Color[] colors = new Color[size * size];
            float center = size / 2f, radius = size / 2f - 1;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    colors[y * size + x] = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) <= radius ? Color.white : Color.clear;
            tex.SetPixels(colors);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.Refresh();
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.Sprite; imp.spritePixelsPerUnit = 32; imp.SaveAndReimport(); }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void CreatePrefabs()
    {
        Sprite sq = CreateSquareSprite(), ci = CreateCircleSprite();
        CreateTankPrefab("PlayerTank", "Player", new Color(0.06f, 0.47f, 0.35f), sq, true);
        CreateTankPrefab("EnemyTank", "Enemy", new Color(0.5f, 0.12f, 0.12f), sq, false);
        CreateBossPrefab(sq);
        CreateBulletPrefab(ci);
        CreateWallPrefab(sq);
        CreateBasePrefab(sq);
        CreateItemPrefabs();
        AssetDatabase.Refresh();
        Debug.Log("Prefabs 创建完成");
    }

    static void CreateTankPrefab(string name, string tag, Color color, Sprite sprite, bool isPlayer)
    {
        GameObject obj = new GameObject(name);
        obj.tag = tag;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = color; sr.sortingOrder = 5;
        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        if (isPlayer) obj.AddComponent<PlayerTank>();
        else obj.AddComponent<EnemyTank>();
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/" + name + ".prefab");
        DestroyImmediate(obj);
    }

    static void CreateBossPrefab(Sprite sprite)
    {
        GameObject obj = new GameObject("BossTank");
        obj.tag = "Enemy";
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = new Color(0.6f, 0.2f, 0.8f); sr.sortingOrder = 5;
        obj.transform.localScale = Vector3.one * 1.5f;
        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        EnemyTank et = obj.AddComponent<EnemyTank>();
        et.isBoss = true; et.maxHP = 300; et.hp = 300;
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/BossTank.prefab");
        DestroyImmediate(obj);
    }

    static void CreateBulletPrefab(Sprite sprite)
    {
        GameObject obj = new GameObject("Bullet");
        obj.tag = "Bullet";
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = new Color(0.1f, 0.7f, 0.5f); sr.sortingOrder = 10;
        obj.transform.localScale = Vector3.one * 0.3f;
        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true; col.radius = 0.4f;
        obj.AddComponent<Bullet>();
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/Bullet.prefab");
        DestroyImmediate(obj);
    }

    static void CreateWallPrefab(Sprite sprite)
    {
        GameObject obj = new GameObject("Wall");
        obj.tag = "Wall";
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = new Color(0.47f, 0.21f, 0.06f); sr.sortingOrder = 1;
        obj.transform.localScale = Vector3.one * 0.8f;
        obj.AddComponent<BoxCollider2D>();
        obj.AddComponent<Wall>();
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/Wall.prefab");
        DestroyImmediate(obj);
    }

    static void CreateBasePrefab(Sprite sprite)
    {
        GameObject obj = new GameObject("Base");
        obj.tag = "Base";
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = new Color(0.96f, 0.62f, 0.04f); sr.sortingOrder = 2;
        obj.transform.localScale = Vector3.one * 1.2f;
        obj.AddComponent<BoxCollider2D>();
        obj.AddComponent<Base>();
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/Base.prefab");
        DestroyImmediate(obj);
    }
    
    static void CreateItemPrefabs()
    {
        // 创建菱形精灵
        Sprite itemSprite = CreateDiamondSprite();
        
        // 创建通用道具预制体
        GameObject obj = new GameObject("Item");
        obj.tag = "Item";
        obj.transform.localScale = Vector3.one * 0.6f;
        
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = itemSprite;
        sr.color = Color.white;
        sr.sortingOrder = 8;
        
        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;
        
        obj.AddComponent<Item>();
        
        PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/Item.prefab");
        DestroyImmediate(obj);
    }
    
    static Sprite CreateDiamondSprite()
    {
        string path = "Assets/Sprites/Diamond.png";
        if (!File.Exists(path))
        {
            int size = 32;
            Texture2D tex = new Texture2D(size, size);
            Color[] colors = new Color[size * size];
            float center = size / 2f;
            
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x - center);
                    float dy = Mathf.Abs(y - center);
                    bool inside = (dx + dy) < center - 2;
                    colors[y * size + x] = inside ? Color.white : Color.clear;
                }
            }
            
            tex.SetPixels(colors);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.Refresh();
            
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spritePixelsPerUnit = 32;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void CreateUI()
    {
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(750, 1334);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // 顶部状态栏
        GameObject topBar = CreatePanel(canvasObj.transform, "TopBar", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -50), new Vector2(0, 100));
        Text levelText = CreateText(topBar.transform, "LevelText", "LV.1", 36, new Vector2(-280, 0));
        Text livesText = CreateText(topBar.transform, "LivesText", "♥ ♥ ♥", 32, new Vector2(-100, 0));
        Text scoreText = CreateText(topBar.transform, "ScoreText", "0", 36, new Vector2(280, 0));

        // 菜单面板
        GameObject menuPanel = CreatePanel(canvasObj.transform, "MenuPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500, 400));
        menuPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.9f);
        CreateText(menuPanel.transform, "TitleText", "坦克大战", 64, new Vector2(0, 80));
        Button startBtn = CreateButton(menuPanel.transform, "StartButton", "开始游戏", new Vector2(0, -50), new Vector2(240, 70));

        // 游戏结束面板
        GameObject gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500, 400));
        gameOverPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.9f);
        gameOverPanel.SetActive(false);
        CreateText(gameOverPanel.transform, "GameOverTitle", "GAME OVER", 56, new Vector2(0, 100));
        Text goScoreText = CreateText(gameOverPanel.transform, "GameOverScoreText", "得分: 0", 36, new Vector2(0, 20));
        Button restartBtn = CreateButton(gameOverPanel.transform, "RestartButton", "重新开始", new Vector2(0, -80), new Vector2(240, 70));

        // 胜利面板
        GameObject victoryPanel = CreatePanel(canvasObj.transform, "VictoryPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(500, 400));
        victoryPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.9f);
        victoryPanel.SetActive(false);
        CreateText(victoryPanel.transform, "VictoryTitle", "VICTORY!", 56, new Vector2(0, 100));
        Text vicScoreText = CreateText(victoryPanel.transform, "VictoryScoreText", "得分: 0", 36, new Vector2(0, 20));
        Button vicRestartBtn = CreateButton(victoryPanel.transform, "VictoryRestartButton", "再来一局", new Vector2(0, -80), new Vector2(240, 70));

        // 关卡过渡面板
        GameObject levelPanel = CreatePanel(canvasObj.transform, "LevelTransitionPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400, 150));
        levelPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        levelPanel.SetActive(false);
        Text levelTransText = CreateText(levelPanel.transform, "LevelTransitionText", "LEVEL 1", 56, Vector2.zero);

        // 控制面板 - 方向键
        GameObject controlPanel = CreatePanel(canvasObj.transform, "ControlPanel", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(300, 300));
        controlPanel.GetComponent<Image>().color = Color.clear;
        Button upBtn = CreateDirButton(controlPanel.transform, "UpButton", "▲", new Vector2(0, 70));
        Button downBtn = CreateDirButton(controlPanel.transform, "DownButton", "▼", new Vector2(0, -70));
        Button leftBtn = CreateDirButton(controlPanel.transform, "LeftButton", "◀", new Vector2(-70, 0));
        Button rightBtn = CreateDirButton(controlPanel.transform, "RightButton", "▶", new Vector2(70, 0));

        // UIManager
        GameObject uiMgrObj = new GameObject("UIManager");
        UIManager uiMgr = uiMgrObj.AddComponent<UIManager>();
        uiMgr.levelText = levelText; uiMgr.livesText = livesText; uiMgr.scoreText = scoreText;
        uiMgr.menuPanel = menuPanel; uiMgr.startButton = startBtn;
        uiMgr.gameOverPanel = gameOverPanel; uiMgr.restartButton = restartBtn; uiMgr.gameOverScoreText = goScoreText;
        uiMgr.victoryPanel = victoryPanel; uiMgr.victoryRestartButton = vicRestartBtn; uiMgr.victoryScoreText = vicScoreText;
        uiMgr.levelTransitionPanel = levelPanel; uiMgr.levelTransitionText = levelTransText;
        uiMgr.controlPanel = controlPanel;

        // TouchController
        GameObject touchObj = new GameObject("TouchController");
        TouchController tc = touchObj.AddComponent<TouchController>();
        tc.upBtn = upBtn; tc.downBtn = downBtn; tc.leftBtn = leftBtn; tc.rightBtn = rightBtn;

        Debug.Log("UI 创建完成");
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.anchoredPosition = pos; rect.sizeDelta = size;
        obj.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
        return obj;
    }

    static Text CreateText(Transform parent, string name, string content, int fontSize, Vector2 pos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos; rect.sizeDelta = new Vector2(400, 80);
        Text text = obj.AddComponent<Text>();
        text.text = content; text.fontSize = fontSize; text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return text;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos; rect.sizeDelta = size;
        obj.AddComponent<Image>().color = new Color(0.2f, 0.6f, 0.4f);
        Button btn = obj.AddComponent<Button>();
        CreateText(obj.transform, "Text", label, 32, Vector2.zero).GetComponent<RectTransform>().sizeDelta = size;
        return btn;
    }

    static Button CreateDirButton(Transform parent, string name, string label, Vector2 pos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos; rect.sizeDelta = new Vector2(60, 60);
        obj.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.25f);
        Button btn = obj.AddComponent<Button>();
        CreateText(obj.transform, "Text", label, 36, Vector2.zero).GetComponent<RectTransform>().sizeDelta = new Vector2(60, 60);
        return btn;
    }

    static void SetupScene()
    {
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gmObj.AddComponent<WXAdapter>();
        gm.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerTank.prefab");
        gm.enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnemyTank.prefab");
        gm.bossPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/BossTank.prefab");
        gm.bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        gm.wallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Wall.prefab");
        gm.basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Base.prefab");
        gm.itemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Item.prefab");
        Camera.main.backgroundColor = new Color(0.05f, 0.05f, 0.08f);
        Camera.main.orthographicSize = 6f;
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        Debug.Log("场景设置完成");
    }
}
