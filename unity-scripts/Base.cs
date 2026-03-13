using UnityEngine;

public class Base : MonoBehaviour
{
    public int hp = 5;
    public int maxHP = 5;
    
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameObject.tag = "Base";
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.96f, 0.62f, 0.04f); // 金色
        }
    }
    
    public void TakeDamage()
    {
        hp--;
        
        if (spriteRenderer != null)
        {
            if (hp <= 0)
            {
                // 被摧毁
                spriteRenderer.color = Color.gray;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnBaseDestroyed();
                }
            }
            else if (hp <= 2)
            {
                // 血量低时变红
                spriteRenderer.color = new Color(0.9f, 0.3f, 0.3f);
            }
            else
            {
                // 受损变暗
                float ratio = (float)hp / maxHP;
                spriteRenderer.color = new Color(0.96f * ratio, 0.62f * ratio, 0.04f);
            }
        }
    }
}
