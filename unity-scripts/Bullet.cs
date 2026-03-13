using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 20;
    public bool isPlayerBullet = true;
    
    private Vector2 direction;
    private SpriteRenderer spriteRenderer;
    private bool initialized = false;
    private bool destroyed = false; // 防止重复销毁
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameObject.tag = "Bullet";
    }
    
    // 使用 Init 方法替代在 Start 中设置，确保参数已传入
    public void Init(int dmg, bool isPlayer, Vector2 dir)
    {
        damage = dmg;
        isPlayerBullet = isPlayer;
        direction = dir.normalized;
        initialized = true;
        
        // 设置颜色
        if (spriteRenderer != null)
        {
            spriteRenderer.color = isPlayerBullet ? 
                new Color(0.1f, 0.7f, 0.5f) :  // 绿色玩家子弹
                new Color(0.9f, 0.3f, 0.3f);   // 红色敌人子弹
        }
        
        // 5秒后自动销毁
        Destroy(gameObject, 5f);
    }
    
    // 兼容旧的调用方式
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        if (!initialized)
        {
            initialized = true;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isPlayerBullet ? 
                    new Color(0.1f, 0.7f, 0.5f) : 
                    new Color(0.9f, 0.3f, 0.3f);
            }
            Destroy(gameObject, 5f);
        }
    }
    
    void Update()
    {
        if (!initialized || destroyed) return;
        
        transform.position += (Vector3)direction * speed * Time.deltaTime;
        
        // 边界检测
        if (Mathf.Abs(transform.position.x) > 5f || 
            Mathf.Abs(transform.position.y) > 6f)
        {
            destroyed = true;
            Destroy(gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || destroyed) return;
        
        // 忽略其他子弹
        if (other.CompareTag("Bullet")) return;
        
        if (other.CompareTag("Wall"))
        {
            Wall wall = other.GetComponent<Wall>();
            if (wall != null)
            {
                wall.TakeDamage();
            }
            destroyed = true;
            Destroy(gameObject);
        }
        else if (isPlayerBullet && other.CompareTag("Enemy"))
        {
            EnemyTank enemy = other.GetComponent<EnemyTank>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            destroyed = true;
            Destroy(gameObject);
        }
        else if (!isPlayerBullet && other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPlayerHit(damage);
            }
            destroyed = true;
            Destroy(gameObject);
        }
        else if (!isPlayerBullet && other.CompareTag("Base"))
        {
            Base b = other.GetComponent<Base>();
            if (b != null)
            {
                b.TakeDamage();
            }
            destroyed = true;
            Destroy(gameObject);
        }
    }
}
