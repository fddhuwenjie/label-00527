using UnityEngine;

/// <summary>
/// 道具系统 - 支持速度提升、伤害提升、血量恢复、护甲
/// </summary>
public class Item : MonoBehaviour
{
    public enum ItemType
    {
        SpeedBoost,     // 速度提升
        DamageBoost,    // 伤害提升
        HealthRestore,  // 血量恢复
        Armor           // 护甲/护盾
    }
    
    [Header("道具设置")]
    public ItemType itemType;
    public float duration = 10f;        // 效果持续时间（速度/伤害/护甲）
    public float speedMultiplier = 1.5f; // 速度倍率
    public int damageBonus = 20;         // 伤害加成
    public int healthAmount = 50;        // 恢复血量
    public float armorDuration = 8f;     // 护甲持续时间
    
    [Header("视觉效果")]
    public float floatSpeed = 1f;
    public float floatAmount = 0.1f;
    
    private Vector3 startPos;
    private float spawnTime;
    private float lifetime = 15f;  // 道具存在时间
    private SpriteRenderer spriteRenderer;
    
    // 道具颜色配置
    private static readonly Color SpeedColor = new Color(0.2f, 0.8f, 1f);      // 蓝色 - 速度
    private static readonly Color DamageColor = new Color(1f, 0.3f, 0.3f);     // 红色 - 伤害
    private static readonly Color HealthColor = new Color(0.3f, 1f, 0.3f);     // 绿色 - 血量
    private static readonly Color ArmorColor = new Color(1f, 0.8f, 0.2f);      // 金色 - 护甲
    
    void Start()
    {
        startPos = transform.position;
        spawnTime = Time.time;
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            SetColorByType();
        }
        
        gameObject.tag = "Item";
        
        // 添加碰撞器（如果没有）
        if (GetComponent<Collider2D>() == null)
        {
            CircleCollider2D col = gameObject.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
        }
    }
    
    void SetColorByType()
    {
        switch (itemType)
        {
            case ItemType.SpeedBoost:
                spriteRenderer.color = SpeedColor;
                break;
            case ItemType.DamageBoost:
                spriteRenderer.color = DamageColor;
                break;
            case ItemType.HealthRestore:
                spriteRenderer.color = HealthColor;
                break;
            case ItemType.Armor:
                spriteRenderer.color = ArmorColor;
                break;
        }
    }
    
    void Update()
    {
        // 浮动动画
        float newY = startPos.y + Mathf.Sin((Time.time - spawnTime) * floatSpeed) * floatAmount;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
        
        // 闪烁效果（快消失时）
        float timeLeft = lifetime - (Time.time - spawnTime);
        if (timeLeft < 3f && spriteRenderer != null)
        {
            float alpha = Mathf.PingPong(Time.time * 5f, 1f) * 0.5f + 0.5f;
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }
        
        // 超时销毁
        if (Time.time - spawnTime > lifetime)
        {
            Destroy(gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerTank player = other.GetComponent<PlayerTank>();
            if (player != null)
            {
                ApplyEffect(player);
                
                // 显示拾取提示
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowItemPickup(GetItemName());
                }
                
                Destroy(gameObject);
            }
        }
    }
    
    void ApplyEffect(PlayerTank player)
    {
        switch (itemType)
        {
            case ItemType.SpeedBoost:
                player.ApplySpeedBoost(speedMultiplier, duration);
                break;
            case ItemType.DamageBoost:
                player.ApplyDamageBoost(damageBonus, duration);
                break;
            case ItemType.HealthRestore:
                player.RestoreHealth(healthAmount);
                break;
            case ItemType.Armor:
                player.SetShield(armorDuration);
                break;
        }
    }
    
    string GetItemName()
    {
        switch (itemType)
        {
            case ItemType.SpeedBoost: return "速度提升";
            case ItemType.DamageBoost: return "伤害提升";
            case ItemType.HealthRestore: return "血量恢复";
            case ItemType.Armor: return "护甲";
            default: return "道具";
        }
    }
    
    /// <summary>
    /// 静态方法：创建道具
    /// </summary>
    public static Item CreateItem(ItemType type, Vector3 position)
    {
        GameObject obj = new GameObject("Item_" + type.ToString());
        obj.transform.position = position;
        obj.transform.localScale = Vector3.one * 0.6f;
        
        // 添加精灵渲染器
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = CreateItemSprite();
        sr.sortingOrder = 8;
        
        // 添加道具组件
        Item item = obj.AddComponent<Item>();
        item.itemType = type;
        
        return item;
    }
    
    static Sprite CreateItemSprite()
    {
        // 创建星形/菱形纹理
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Color[] colors = new Color[size * size];
        
        float center = size / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // 菱形形状
                float dx = Mathf.Abs(x - center);
                float dy = Mathf.Abs(y - center);
                bool inside = (dx + dy) < center - 2;
                colors[y * size + x] = inside ? Color.white : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
