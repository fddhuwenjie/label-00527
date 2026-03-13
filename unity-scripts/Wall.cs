using UnityEngine;

public class Wall : MonoBehaviour
{
    public bool destructible = true;
    public int hp = 2;
    
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameObject.tag = "Wall";
        
        // 延迟一帧更新颜色，确保 destructible 已被设置
        Invoke("UpdateColor", 0.01f);
    }
    
    // 外部调用时也更新颜色
    public void SetDestructible(bool value)
    {
        destructible = value;
        UpdateColor();
    }
    
    void UpdateColor()
    {
        if (spriteRenderer == null) return;
        
        if (destructible)
        {
            spriteRenderer.color = new Color(0.47f, 0.21f, 0.06f); // 棕色砖墙
        }
        else
        {
            spriteRenderer.color = new Color(0.4f, 0.44f, 0.48f); // 灰色钢墙
        }
    }
    
    public void TakeDamage()
    {
        if (!destructible) return;
        
        hp--;
        
        // 受损变色
        if (hp == 1 && spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.6f, 0.35f, 0.15f); // 浅棕色
        }
        
        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
