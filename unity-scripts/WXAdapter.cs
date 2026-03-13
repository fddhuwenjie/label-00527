using UnityEngine;

/// <summary>
/// 微信小游戏适配器
/// 处理微信小游戏特有的功能和兼容性问题
/// </summary>
public class WXAdapter : MonoBehaviour
{
    public static WXAdapter Instance;
    
    [Header("Screen Settings")]
    public bool autoAdaptScreen = true;
    
    private float safeAreaTop = 0;
    private float safeAreaBottom = 0;
    
    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitWX();
    }
    
    void InitWX()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // 微信小游戏环境下的初始化
        // 需要配合微信 SDK 使用
        Debug.Log("WX MiniGame Environment Detected");
        
        // 获取安全区域
        GetSafeArea();
        
        // 设置帧率
        Application.targetFrameRate = 60;
        
        // 禁用多点触控（可选）
        // Input.multiTouchEnabled = false;
#endif
    }
    
    void GetSafeArea()
    {
        // 获取屏幕安全区域
        Rect safeArea = Screen.safeArea;
        
        safeAreaTop = Screen.height - safeArea.yMax;
        safeAreaBottom = safeArea.yMin;
        
        Debug.Log($"Safe Area - Top: {safeAreaTop}, Bottom: {safeAreaBottom}");
    }
    
    public float GetSafeAreaTop()
    {
        return safeAreaTop;
    }
    
    public float GetSafeAreaBottom()
    {
        return safeAreaBottom;
    }
    
    /// <summary>
    /// 显示微信分享菜单
    /// </summary>
    public void ShowShareMenu()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // 调用微信 SDK 的分享功能
        // WX.ShowShareMenu();
        Debug.Log("Show Share Menu");
#endif
    }
    
    /// <summary>
    /// 震动反馈
    /// </summary>
    public void Vibrate()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // 调用微信 SDK 的震动功能
        // WX.VibrateShort();
#endif
        // 编辑器中使用 Handheld
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
    
    /// <summary>
    /// 保存游戏数据到本地存储
    /// </summary>
    public void SaveData(string key, string value)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // WX.SetStorageSync(key, value);
#endif
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// 从本地存储读取数据
    /// </summary>
    public string LoadData(string key, string defaultValue = "")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // return WX.GetStorageSync(key) ?? defaultValue;
#endif
        return PlayerPrefs.GetString(key, defaultValue);
    }
}
