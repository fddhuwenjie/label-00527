using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// UI管理器 - 处理所有UI显示和交互
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [Header("顶部状态栏")]
    public Text levelText;
    public Text livesText;
    public Text scoreText;
    public Slider hpSlider;
    public Image hpFill;
    public Text enemyCountText;
    
    [Header("菜单面板")]
    public GameObject menuPanel;
    public Button startButton;
    public Text titleText;
    
    [Header("游戏结束面板")]
    public GameObject gameOverPanel;
    public Button restartButton;
    public Text gameOverScoreText;
    
    [Header("胜利面板")]
    public GameObject victoryPanel;
    public Button victoryRestartButton;
    public Text victoryScoreText;
    
    [Header("关卡过渡")]
    public GameObject levelTransitionPanel;
    public Text levelTransitionText;
    
    [Header("控制区")]
    public GameObject controlPanel;
    
    [Header("道具提示")]
    public GameObject itemPickupPanel;
    public Text itemPickupText;
    private Coroutine itemPickupCoroutine;
    
    void Awake()
    {
        Instance = this;
        SetupButtons();
    }
    
    void SetupButtons()
    {
        // 菜单按钮
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(OnStartClick);
        }
        
        // 重新开始按钮
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(OnRestartClick);
        }
        
        // 胜利重新开始按钮
        if (victoryRestartButton != null)
        {
            victoryRestartButton.onClick.RemoveAllListeners();
            victoryRestartButton.onClick.AddListener(OnRestartClick);
        }
    }
    
    void OnStartClick()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
    
    void OnRestartClick()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Restart();
        }
    }
    
    /// <summary>
    /// 显示菜单
    /// </summary>
    public void ShowMenu()
    {
        SetPanelActive(menuPanel, true);
        SetPanelActive(gameOverPanel, false);
        SetPanelActive(victoryPanel, false);
        SetPanelActive(levelTransitionPanel, false);
        SetPanelActive(controlPanel, false);
    }
    
    /// <summary>
    /// 隐藏菜单，显示游戏UI
    /// </summary>
    public void ShowGameUI()
    {
        SetPanelActive(menuPanel, false);
        SetPanelActive(gameOverPanel, false);
        SetPanelActive(victoryPanel, false);
        SetPanelActive(controlPanel, true);
    }
    
    /// <summary>
    /// 显示关卡过渡
    /// </summary>
    public void ShowLevelTransition(int level)
    {
        if (levelTransitionPanel != null && levelTransitionText != null)
        {
            levelTransitionText.text = "LEVEL " + level;
            SetPanelActive(levelTransitionPanel, true);
            StartCoroutine(HideLevelTransition());
        }
    }
    
    IEnumerator HideLevelTransition()
    {
        yield return new WaitForSecondsRealtime(1.5f); // 使用 Realtime 避免 Time.timeScale 影响
        SetPanelActive(levelTransitionPanel, false);
    }
    
    /// <summary>
    /// 显示游戏结束
    /// </summary>
    public void ShowGameOver(int score)
    {
        SetPanelActive(gameOverPanel, true);
        SetPanelActive(controlPanel, false);
        
        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = "得分: " + score;
        }
    }
    
    /// <summary>
    /// 显示胜利
    /// </summary>
    public void ShowVictory(int score)
    {
        SetPanelActive(victoryPanel, true);
        SetPanelActive(controlPanel, false);
        
        if (victoryScoreText != null)
        {
            victoryScoreText.text = "得分: " + score;
        }
    }
    
    /// <summary>
    /// 更新状态栏
    /// </summary>
    public void UpdateStatus(int level, int lives, int score, int hp, int enemyCount)
    {
        if (levelText != null)
        {
            levelText.text = "LV." + level;
        }
        
        if (livesText != null)
        {
            livesText.text = "";
            for (int i = 0; i < lives; i++)
            {
                livesText.text += "♥ ";
            }
        }
        
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        
        if (hpSlider != null)
        {
            hpSlider.value = Mathf.Clamp01(hp / 100f);
        }
        
        // 血条颜色
        if (hpFill != null)
        {
            hpFill.color = hp > 30 ? 
                new Color(0.3f, 0.85f, 0.5f) :  // 绿色
                new Color(0.9f, 0.3f, 0.3f);    // 红色
        }
        
        if (enemyCountText != null)
        {
            enemyCountText.text = "敌人: " + enemyCount;
        }
    }
    
    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }
    
    /// <summary>
    /// 显示道具拾取提示
    /// </summary>
    public void ShowItemPickup(string itemName)
    {
        // 如果没有专门的道具提示面板，动态创建
        if (itemPickupPanel == null)
        {
            CreateItemPickupUI();
        }
        
        if (itemPickupText != null)
        {
            itemPickupText.text = "获得: " + itemName;
        }
        
        SetPanelActive(itemPickupPanel, true);
        
        // 取消之前的隐藏协程
        if (itemPickupCoroutine != null)
        {
            StopCoroutine(itemPickupCoroutine);
        }
        itemPickupCoroutine = StartCoroutine(HideItemPickup());
    }
    
    IEnumerator HideItemPickup()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        SetPanelActive(itemPickupPanel, false);
    }
    
    /// <summary>
    /// 动态创建道具提示UI
    /// </summary>
    void CreateItemPickupUI()
    {
        // 查找Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;
        
        // 创建面板
        itemPickupPanel = new GameObject("ItemPickupPanel");
        itemPickupPanel.transform.SetParent(canvas.transform);
        
        RectTransform rect = itemPickupPanel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.7f);
        rect.anchorMax = new Vector2(0.5f, 0.7f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(300, 60);
        
        Image bg = itemPickupPanel.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);
        
        // 创建文本
        GameObject textObj = new GameObject("ItemPickupText");
        textObj.transform.SetParent(itemPickupPanel.transform);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        itemPickupText = textObj.AddComponent<Text>();
        itemPickupText.text = "";
        itemPickupText.fontSize = 28;
        itemPickupText.color = new Color(0.3f, 1f, 0.5f);
        itemPickupText.alignment = TextAnchor.MiddleCenter;
        itemPickupText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        
        itemPickupPanel.SetActive(false);
    }
}
