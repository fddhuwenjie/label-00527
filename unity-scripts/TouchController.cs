using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TouchController : MonoBehaviour
{
    public Button upBtn;
    public Button downBtn;
    public Button leftBtn;
    public Button rightBtn;
    
    private PlayerTank player;
    private Vector2 currentDir = Vector2.zero;
    private bool initialized = false;
    
    void Start()
    {
        InitButtons();
    }
    
    void InitButtons()
    {
        if (initialized) return;
        initialized = true;
        
        // 上
        if (upBtn != null) SetupButton(upBtn, Vector2.up);
        // 下
        if (downBtn != null) SetupButton(downBtn, Vector2.down);
        // 左
        if (leftBtn != null) SetupButton(leftBtn, Vector2.left);
        // 右
        if (rightBtn != null) SetupButton(rightBtn, Vector2.right);
    }
    
    void SetupButton(Button btn, Vector2 dir)
    {
        // 检查是否已有 EventTrigger
        EventTrigger trigger = btn.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = btn.gameObject.AddComponent<EventTrigger>();
        }
        else
        {
            trigger.triggers.Clear();
        }
        
        // 按下事件
        EventTrigger.Entry pointerDown = new EventTrigger.Entry();
        pointerDown.eventID = EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { OnButtonDown(dir); });
        trigger.triggers.Add(pointerDown);
        
        // 抬起事件
        EventTrigger.Entry pointerUp = new EventTrigger.Entry();
        pointerUp.eventID = EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { OnButtonUp(); });
        trigger.triggers.Add(pointerUp);
    }
    
    void OnButtonDown(Vector2 dir)
    {
        currentDir = dir;
        UpdatePlayerDirection();
        
        // 按钮高亮反馈
        HighlightButton(dir, true);
    }
    
    void OnButtonUp()
    {
        HighlightButton(currentDir, false);
        currentDir = Vector2.zero;
        UpdatePlayerDirection();
    }
    
    void HighlightButton(Vector2 dir, bool highlight)
    {
        Button btn = null;
        if (dir == Vector2.up) btn = upBtn;
        else if (dir == Vector2.down) btn = downBtn;
        else if (dir == Vector2.left) btn = leftBtn;
        else if (dir == Vector2.right) btn = rightBtn;
        
        if (btn != null)
        {
            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.color = highlight ? 
                    new Color(0.3f, 0.85f, 0.5f) :  // 高亮绿色
                    new Color(0.2f, 0.2f, 0.25f);   // 默认深灰
            }
        }
    }
    
    void UpdatePlayerDirection()
    {
        // 每次都重新查找玩家，因为重新开始游戏后引用会失效
        player = FindObjectOfType<PlayerTank>();
        
        if (player != null)
        {
            player.SetMoveDirection(currentDir);
        }
    }
    
    // 当玩家重生时重置引用
    public void ResetPlayerReference()
    {
        player = null;
    }
    
    void Update()
    {
        // 键盘支持（调试用）
        Vector2 keyDir = Vector2.zero;
        
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            keyDir = Vector2.up;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            keyDir = Vector2.down;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            keyDir = Vector2.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            keyDir = Vector2.right;
        
        if (keyDir != Vector2.zero)
        {
            if (currentDir != keyDir)
            {
                HighlightButton(currentDir, false);
                currentDir = keyDir;
                HighlightButton(currentDir, true);
                UpdatePlayerDirection();
            }
        }
        else if (currentDir != Vector2.zero)
        {
            // 键盘松开时
            bool anyKeyHeld = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) ||
                              Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
                              Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) ||
                              Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
            
            if (!anyKeyHeld && !Input.GetMouseButton(0))
            {
                HighlightButton(currentDir, false);
                currentDir = Vector2.zero;
                UpdatePlayerDirection();
            }
        }
    }
}
