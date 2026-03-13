using UnityEngine;

public class PlayerTank : MonoBehaviour
{
    [Header("基础属性")]
    public float speed = 3f;
    public float baseSpeed = 3f;
    public float fireRate = 0.2f;
    public int damage = 20;
    public int baseDamage = 20;
    public int hp = 100;
    public int maxHP = 100;
    public bool hasShield = false;
    
    [Header("道具效果状态")]
    public bool hasSpeedBoost = false;
    public bool hasDamageBoost = false;
    
    private float lastFireTime;
    private float shieldEndTime;
    private float speedBoostEndTime;
    private float damageBoostEndTime;
    private Vector2 moveDir;
    private SpriteRenderer spriteRenderer;
    private GameObject shieldObj;
    private GameObject speedEffectObj;
    private GameObject damageEffectObj;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.06f, 0.47f, 0.35f); // 绿色坦克
        }
        
        gameObject.tag = "Player";
        
        // 创建护盾显示（圆形）
        shieldObj = new GameObject("Shield");
        shieldObj.transform.SetParent(transform);
        shieldObj.transform.localPosition = Vector3.zero;
        shieldObj.transform.localScale = Vector3.one * 2f;
        
        SpriteRenderer shieldSR = shieldObj.AddComponent<SpriteRenderer>();
        shieldSR.sprite = CreateCircleSprite();
        shieldSR.color = new Color(0.4f, 0.6f, 1f, 0.3f);
        shieldSR.sortingOrder = 10;
        shieldObj.SetActive(false);
    }
    
    Sprite CreateCircleSprite()
    {
        // 创建简单的圆形纹理
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Color[] colors = new Color[size * size];
        
        float center = size / 2f;
        float radius = size / 2f - 1;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                colors[y * size + x] = dist <= radius ? Color.white : Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    void Update()
    {
        // 护盾检测
        if (hasShield && Time.time > shieldEndTime)
        {
            hasShield = false;
            if (shieldObj != null) shieldObj.SetActive(false);
        }
        
        // 速度提升检测
        if (hasSpeedBoost && Time.time > speedBoostEndTime)
        {
            hasSpeedBoost = false;
            speed = baseSpeed;
            if (speedEffectObj != null) speedEffectObj.SetActive(false);
        }
        
        // 伤害提升检测
        if (hasDamageBoost && Time.time > damageBoostEndTime)
        {
            hasDamageBoost = false;
            damage = baseDamage;
            if (damageEffectObj != null) damageEffectObj.SetActive(false);
        }
        
        // 移动
        if (moveDir != Vector2.zero)
        {
            Move(moveDir);
        }
        
        // 自动射击
        AutoFire();
    }
    
    public void SetMoveDirection(Vector2 dir)
    {
        moveDir = dir;
    }
    
    void Move(Vector2 dir)
    {
        // 设置朝向
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        
        // 计算新位置
        Vector3 newPos = transform.position + (Vector3)dir.normalized * speed * Time.deltaTime;
        
        // 边界检测
        newPos.x = Mathf.Clamp(newPos.x, -4f, 4f);
        newPos.y = Mathf.Clamp(newPos.y, -4.5f, 4.5f);
        
        // 碰撞检测 - 使用 LayerMask 排除自己
        Collider2D[] hits = Physics2D.OverlapCircleAll(newPos, 0.4f);
        bool canMove = true;
        
        foreach (var hit in hits)
        {
            if (hit != null && hit.gameObject != gameObject)
            {
                // 检查是否是墙壁、敌人或基地
                if (hit.CompareTag("Wall") || hit.CompareTag("Enemy") || hit.CompareTag("Base"))
                {
                    canMove = false;
                    break;
                }
            }
        }
        
        if (canMove)
        {
            transform.position = newPos;
        }
    }
    
    void AutoFire()
    {
        if (Time.time - lastFireTime < fireRate) return;
        lastFireTime = Time.time;
        
        Fire();
    }
    
    void Fire()
    {
        if (GameManager.Instance == null || GameManager.Instance.bulletPrefab == null) return;
        
        GameObject bullet = Instantiate(
            GameManager.Instance.bulletPrefab,
            transform.position + transform.up * 0.6f,
            transform.rotation
        );
        
        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.Init(damage, true, transform.up);
        }
    }
    
    public void SetShield(float duration)
    {
        hasShield = true;
        shieldEndTime = Time.time + duration;
        if (shieldObj != null) shieldObj.SetActive(true);
    }
    
    /// <summary>
    /// 应用速度提升效果
    /// </summary>
    public void ApplySpeedBoost(float multiplier, float duration)
    {
        hasSpeedBoost = true;
        speed = baseSpeed * multiplier;
        speedBoostEndTime = Time.time + duration;
        
        // 创建速度效果显示
        if (speedEffectObj == null)
        {
            speedEffectObj = CreateEffectIndicator(new Color(0.2f, 0.8f, 1f, 0.4f), 1.3f);
        }
        speedEffectObj.SetActive(true);
    }
    
    /// <summary>
    /// 应用伤害提升效果
    /// </summary>
    public void ApplyDamageBoost(int bonus, float duration)
    {
        hasDamageBoost = true;
        damage = baseDamage + bonus;
        damageBoostEndTime = Time.time + duration;
        
        // 创建伤害效果显示
        if (damageEffectObj == null)
        {
            damageEffectObj = CreateEffectIndicator(new Color(1f, 0.3f, 0.3f, 0.4f), 1.5f);
        }
        damageEffectObj.SetActive(true);
    }
    
    /// <summary>
    /// 恢复血量
    /// </summary>
    public void RestoreHealth(int amount)
    {
        hp = Mathf.Min(hp + amount, maxHP);
        
        // 更新UI
        if (GameManager.Instance != null)
        {
            // 触发UI更新
            GameManager.Instance.OnPlayerHealed();
        }
    }
    
    /// <summary>
    /// 创建效果指示器
    /// </summary>
    GameObject CreateEffectIndicator(Color color, float scale)
    {
        GameObject obj = new GameObject("EffectIndicator");
        obj.transform.SetParent(transform);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localScale = Vector3.one * scale;
        
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = color;
        sr.sortingOrder = 9;
        obj.SetActive(false);
        
        return obj;
    }
    
    /// <summary>
    /// 重置所有道具效果（用于重生）
    /// </summary>
    public void ResetBuffs()
    {
        hasSpeedBoost = false;
        hasDamageBoost = false;
        speed = baseSpeed;
        damage = baseDamage;
        hp = maxHP;
        
        if (speedEffectObj != null) speedEffectObj.SetActive(false);
        if (damageEffectObj != null) damageEffectObj.SetActive(false);
    }
}
