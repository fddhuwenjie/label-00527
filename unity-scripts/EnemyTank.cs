using UnityEngine;

public class EnemyTank : MonoBehaviour
{
    public float speed = 1f;
    public float fireRate = 1f;
    public int damage = 8;
    public int hp = 25;
    public int maxHP = 25;
    public bool isBoss = false;
    
    private float lastFireTime;
    private float lastDirChangeTime;
    private Vector2 moveDir;
    private SpriteRenderer spriteRenderer;
    private Transform playerTransform; // 缓存玩家引用
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameObject.tag = "Enemy";
        
        if (isBoss)
        {
            transform.localScale = Vector3.one * 1.5f;
            spriteRenderer.color = new Color(0.6f, 0.2f, 0.8f); // 紫色Boss
            speed = 0.6f;
            fireRate = 0.5f;
            damage = 12;
        }
        else
        {
            spriteRenderer.color = new Color(0.5f, 0.12f, 0.12f); // 红色敌人
        }
        
        ChangeDirection();
        lastFireTime = Time.time + Random.Range(0f, 1f); // 随机初始射击延迟
    }
    
    void Update()
    {
        // 定时改变方向
        if (Time.time - lastDirChangeTime > Random.Range(0.8f, 1.5f))
        {
            ChangeDirection();
        }
        
        // 移动
        Move();
        
        // 射击
        if (Time.time - lastFireTime > fireRate)
        {
            Fire();
            lastFireTime = Time.time;
        }
    }
    
    void ChangeDirection()
    {
        lastDirChangeTime = Time.time;
        
        // 缓存玩家引用，避免每次 FindObjectOfType
        if (playerTransform == null)
        {
            PlayerTank player = FindObjectOfType<PlayerTank>();
            if (player != null) playerTransform = player.transform;
        }
        
        // 40%概率朝向玩家
        if (playerTransform != null && Random.value < 0.4f)
        {
            Vector2 toPlayer = playerTransform.position - transform.position;
            if (Mathf.Abs(toPlayer.x) > Mathf.Abs(toPlayer.y))
            {
                moveDir = toPlayer.x > 0 ? Vector2.right : Vector2.left;
            }
            else
            {
                moveDir = toPlayer.y > 0 ? Vector2.up : Vector2.down;
            }
        }
        else
        {
            // 随机方向
            int r = Random.Range(0, 4);
            switch (r)
            {
                case 0: moveDir = Vector2.up; break;
                case 1: moveDir = Vector2.down; break;
                case 2: moveDir = Vector2.left; break;
                case 3: moveDir = Vector2.right; break;
            }
        }
        
        // 设置朝向
        float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    void Move()
    {
        Vector3 newPos = transform.position + (Vector3)moveDir * speed * Time.deltaTime;
        
        // 边界检测
        newPos.x = Mathf.Clamp(newPos.x, -4f, 4f);
        newPos.y = Mathf.Clamp(newPos.y, -4.5f, 4.5f);
        
        // 碰撞检测
        Collider2D[] hits = Physics2D.OverlapCircleAll(newPos, 0.4f);
        bool canMove = true;
        
        foreach (var hit in hits)
        {
            if (hit != null && hit.gameObject != gameObject)
            {
                if (hit.CompareTag("Wall") || hit.CompareTag("Player") || 
                    hit.CompareTag("Enemy") || hit.CompareTag("Base"))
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
        else
        {
            ChangeDirection();
        }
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
            b.Init(damage, false, transform.up);
        }
    }
    
    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        
        // 受伤闪烁效果
        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(FlashRed());
        }
        
        if (hp <= 0)
        {
            // 尝试掉落道具
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TryDropItem(transform.position);
                GameManager.Instance.OnEnemyKilled(this);
            }
            Destroy(gameObject);
        }
    }
    
    System.Collections.IEnumerator FlashRed()
    {
        Color original = spriteRenderer.color;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null) spriteRenderer.color = original;
    }
}
