using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject enemyPrefab;
    public GameObject bossPrefab;
    public GameObject bulletPrefab;
    public GameObject wallPrefab;
    public GameObject basePrefab;
    public GameObject itemPrefab;  // 道具预制体
    
    [Header("道具系统")]
    public float itemSpawnInterval = 8f;  // 道具生成间隔
    public float itemSpawnChance = 0.6f;  // 道具生成概率
    private float lastItemSpawnTime;
    
    [Header("UI - 可选，优先使用UIManager")]
    public Text scoreText;
    public Text levelText;
    public Text livesText;
    public Slider hpSlider;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public GameObject menuPanel;
    
    [Header("Game Settings")]
    public int lives = 3;
    public int score = 0;
    public int level = 1;
    
    [Header("Game Area")]
    public float gameWidth = 8f;
    public float gameHeight = 9f;
    
    private PlayerTank player;
    private List<EnemyTank> enemies = new List<EnemyTank>();
    private GameObject baseObj;
    private int enemiesLeft;
    private bool bossSpawned;
    private float lastSpawnTime;
    private bool isPlaying = false;
    
    // 关卡配置 - 与原版一致
    private int[] enemyCounts = { 5, 7, 9, 11, 13 };
    private int[] bossHPs = { 300, 400, 500, 600, 800 };
    
    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
    }
    
    void Start()
    {
        ShowMenu();
    }
    
    public void ShowMenu()
    {
        Time.timeScale = 1;
        isPlaying = false;
        
        // 优先使用 UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMenu();
        }
        else
        {
            if (menuPanel != null) menuPanel.SetActive(true);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }
    }
    
    public void StartGame()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameUI();
        }
        else if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        
        level = 1;
        score = 0;
        lives = 3;
        isPlaying = true;
        StartLevel();
    }
    
    public void StartLevel()
    {
        Time.timeScale = 1;
        isPlaying = true;
        
        // 清理场景
        ClearScene();
        
        // 生成地图
        GenerateMap();
        
        // 生成玩家
        SpawnPlayer();
        
        // 生成敌人
        int lvlIndex = Mathf.Min(level - 1, enemyCounts.Length - 1);
        enemiesLeft = enemyCounts[lvlIndex];
        bossSpawned = false;
        lastSpawnTime = Time.time;
        
        // 初始生成3个敌人
        for (int i = 0; i < Mathf.Min(3, enemiesLeft); i++)
        {
            SpawnEnemy();
            enemiesLeft--;
        }
        
        // 显示关卡过渡
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowLevelTransition(level);
        }
        
        UpdateUI();
    }
    
    void ClearScene()
    {
        // 清理玩家
        if (player != null) 
        {
            Destroy(player.gameObject);
            player = null;
        }
        
        // 清理敌人
        foreach (var e in enemies) 
        {
            if (e != null) Destroy(e.gameObject);
        }
        enemies.Clear();
        
        // 清理基地
        if (baseObj != null) 
        {
            Destroy(baseObj);
            baseObj = null;
        }
        
        // 清理墙壁
        GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");
        foreach (var wall in walls)
        {
            if (wall != null) Destroy(wall);
        }
        
        // 清理子弹
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        foreach (var bullet in bullets)
        {
            if (bullet != null) Destroy(bullet);
        }
    }
    
    void GenerateMap()
    {
        if (basePrefab == null || wallPrefab == null) return;
        
        // 生成基地
        baseObj = Instantiate(basePrefab, new Vector3(0, -4f, 0), Quaternion.identity);
        
        // 玩家出生点（不生成墙壁）
        Vector2 playerSpawn = new Vector2(0, -3f);
        float safeRadius = 1.5f;
        
        // 生成随机墙壁
        int wallCount = 10 + level * 3;
        for (int i = 0; i < wallCount; i++)
        {
            float x = Random.Range(-3.5f, 3.5f);
            float y = Random.Range(-2f, 3f);
            
            // 避开玩家出生点
            if (Vector2.Distance(new Vector2(x, y), playerSpawn) < safeRadius)
            {
                continue;
            }
            
            // 避开基地
            if (y < -3f && Mathf.Abs(x) < 1f)
            {
                continue;
            }
            
            GameObject wall = Instantiate(wallPrefab, new Vector3(x, y, 0), Quaternion.identity);
            
            // 10%概率生成钢墙
            Wall wallScript = wall.GetComponent<Wall>();
            if (wallScript != null && Random.value < 0.1f)
            {
                wallScript.SetDestructible(false);
            }
        }
    }
    
    void SpawnPlayer()
    {
        if (playerPrefab == null) return;
        
        Vector3 pos = new Vector3(0, -3f, 0);
        GameObject obj = Instantiate(playerPrefab, pos, Quaternion.identity);
        player = obj.GetComponent<PlayerTank>();
        
        if (player != null)
        {
            player.SetShield(3f);
        }
    }
    
    public void SpawnEnemy()
    {
        if (enemyPrefab == null) return;
        if (enemies.Count >= 4) return;
        
        float[] xPositions = { -3f, 0f, 3f };
        float x = xPositions[Random.Range(0, 3)];
        Vector3 pos = new Vector3(x, 4f, 0);
        
        GameObject obj = Instantiate(enemyPrefab, pos, Quaternion.identity);
        EnemyTank enemy = obj.GetComponent<EnemyTank>();
        
        if (enemy != null)
        {
            enemies.Add(enemy);
        }
    }
    
    public void SpawnBoss()
    {
        if (bossSpawned) return;
        if (bossPrefab == null) return;
        
        bossSpawned = true;
        
        Vector3 pos = new Vector3(0, 4f, 0);
        GameObject obj = Instantiate(bossPrefab, pos, Quaternion.identity);
        EnemyTank boss = obj.GetComponent<EnemyTank>();
        
        if (boss != null)
        {
            int lvlIndex = Mathf.Min(level - 1, bossHPs.Length - 1);
            boss.maxHP = bossHPs[lvlIndex];
            boss.hp = boss.maxHP;
            boss.isBoss = true;
            
            enemies.Add(boss);
        }
    }
    
    public void OnEnemyKilled(EnemyTank enemy)
    {
        if (enemy == null) return;
        
        score += enemy.isBoss ? 500 : 100;
        enemies.Remove(enemy);
        
        if (enemy.isBoss)
        {
            if (level >= 5)
            {
                Victory();
            }
            else
            {
                level++;
                Invoke("StartLevel", 2f);
            }
        }
        else if (enemies.Count == 0 && enemiesLeft <= 0 && !bossSpawned)
        {
            SpawnBoss();
        }
        
        UpdateUI();
    }
    
    public void OnPlayerHit(int damage)
    {
        if (player == null || player.hasShield) return;
        
        player.hp -= damage;
        UpdateUI();
        
        if (player.hp <= 0)
        {
            lives--;
            if (lives <= 0)
            {
                GameOver();
            }
            else
            {
                RespawnPlayer();
            }
        }
    }
    
    void RespawnPlayer()
    {
        if (player == null) return;
        
        player.transform.position = new Vector3(0, -3f, 0);
        player.transform.rotation = Quaternion.identity;
        player.hp = 100;
        player.SetMoveDirection(Vector2.zero); // 重置移动方向
        player.SetShield(3f);
        UpdateUI();
    }
    
    public void OnBaseDestroyed()
    {
        GameOver();
    }
    
    void GameOver()
    {
        isPlaying = false;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(score);
        }
        else if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        Time.timeScale = 0;
    }
    
    void Victory()
    {
        isPlaying = false;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowVictory(score);
        }
        else if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
        
        Time.timeScale = 0;
    }
    
    public void Restart()
    {
        Time.timeScale = 1;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameUI();
        }
        else
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }
        
        StartGame();
    }
    
    public void BackToMenu()
    {
        Time.timeScale = 1;
        ClearScene();
        ShowMenu();
    }
    
    void UpdateUI()
    {
        int hp = player != null ? Mathf.Max(0, player.hp) : 0;
        int enemyCount = enemies.Count + enemiesLeft + (bossSpawned ? 0 : 1);
        
        // 优先使用 UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateStatus(level, lives, score, hp, enemyCount);
        }
        else
        {
            if (scoreText != null) scoreText.text = score.ToString();
            if (levelText != null) levelText.text = "LV." + level;
            
            if (livesText != null)
            {
                livesText.text = "";
                for (int i = 0; i < lives; i++) livesText.text += "♥ ";
            }
            
            if (hpSlider != null)
            {
                hpSlider.value = Mathf.Clamp01(hp / 100f);
            }
        }
    }
    
    void Update()
    {
        if (!isPlaying) return;
        
        // 定时生成敌人
        if (enemiesLeft > 0 && enemies.Count < 4)
        {
            if (Time.time - lastSpawnTime > 3f)
            {
                SpawnEnemy();
                enemiesLeft--;
                lastSpawnTime = Time.time;
            }
        }
        
        // 定时生成道具
        if (Time.time - lastItemSpawnTime > itemSpawnInterval)
        {
            if (Random.value < itemSpawnChance)
            {
                SpawnItem();
            }
            lastItemSpawnTime = Time.time;
        }
        
        // 清理已销毁的敌人引用
        enemies.RemoveAll(e => e == null);
    }
    
    /// <summary>
    /// 生成道具
    /// </summary>
    public void SpawnItem()
    {
        // 随机位置（避开边缘和基地）
        float x = Random.Range(-3f, 3f);
        float y = Random.Range(-2f, 3f);
        Vector3 pos = new Vector3(x, y, 0);
        
        // 检查位置是否被占用
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 0.5f);
        if (hits.Length > 0)
        {
            // 位置被占用，尝试其他位置
            for (int i = 0; i < 5; i++)
            {
                x = Random.Range(-3f, 3f);
                y = Random.Range(-2f, 3f);
                pos = new Vector3(x, y, 0);
                hits = Physics2D.OverlapCircleAll(pos, 0.5f);
                if (hits.Length == 0) break;
            }
        }
        
        // 随机道具类型
        Item.ItemType type = (Item.ItemType)Random.Range(0, 4);
        
        // 使用预制体或动态创建
        if (itemPrefab != null)
        {
            GameObject obj = Instantiate(itemPrefab, pos, Quaternion.identity);
            Item item = obj.GetComponent<Item>();
            if (item != null)
            {
                item.itemType = type;
            }
        }
        else
        {
            // 动态创建道具
            Item.CreateItem(type, pos);
        }
    }
    
    /// <summary>
    /// 敌人死亡时有概率掉落道具
    /// </summary>
    public void TryDropItem(Vector3 position)
    {
        // 30%概率掉落道具
        if (Random.value < 0.3f)
        {
            Item.ItemType type = (Item.ItemType)Random.Range(0, 4);
            Item.CreateItem(type, position);
        }
    }
    
    /// <summary>
    /// 玩家恢复血量时更新UI
    /// </summary>
    public void OnPlayerHealed()
    {
        UpdateUI();
    }
}
