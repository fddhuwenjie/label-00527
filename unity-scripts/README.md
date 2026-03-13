# Unity 坦克大战 - 微信小游戏

## 🚀 快速开始

### 方式一：使用完整项目（推荐）

1. 用 Unity Hub 打开 `TankBattle-Unity/` 文件夹
2. Unity 版本：2021.3 LTS 或更高
3. 在 Unity 菜单点击：**坦克大战 → 一键设置项目**
4. 等待自动创建完成
5. 点击 Play 测试游戏

### 方式二：导入脚本到现有项目

1. 创建 Unity 项目（2D 模板，2021.3 LTS+）
2. 将 `unity-scripts/` 下所有文件复制到 `Assets/Scripts/`
3. 在 Unity 菜单点击：**坦克大战 → 一键设置项目**
4. 等待自动创建完成
5. 点击 Play 测试游戏

## 项目结构

```
TankBattle-Unity/
├── Assets/
│   ├── Scripts/          # 游戏脚本
│   │   ├── Editor/       # 编辑器扩展
│   │   │   └── AutoSetup.cs
│   │   ├── GameManager.cs
│   │   ├── PlayerTank.cs
│   │   ├── EnemyTank.cs
│   │   ├── Bullet.cs
│   │   ├── Item.cs       # 道具系统
│   │   ├── Wall.cs
│   │   ├── Base.cs
│   │   ├── UIManager.cs
│   │   ├── TouchController.cs
│   │   └── WXAdapter.cs
│   ├── Prefabs/          # 预制体（自动生成）
│   ├── Sprites/          # 精灵图（自动生成）
│   └── Scenes/           # 场景
├── Packages/
│   └── manifest.json
└── ProjectSettings/
    ├── ProjectSettings.asset
    ├── TagManager.asset
    ├── Physics2DSettings.asset
    └── ...
```

## 脚本列表

| 脚本 | 功能 |
|------|------|
| GameManager.cs | 游戏管理、关卡控制、道具生成 |
| UIManager.cs | UI管理、面板切换、道具拾取提示 |
| PlayerTank.cs | 玩家坦克、自动射击、护盾、道具效果 |
| EnemyTank.cs | 敌人AI、Boss、道具掉落 |
| Item.cs | 道具系统（速度/伤害/血量/护甲） |
| Bullet.cs | 子弹移动、碰撞检测 |
| TouchController.cs | 触摸方向键控制 |
| Wall.cs | 墙壁（可破坏/不可破坏） |
| Base.cs | 基地 |
| WXAdapter.cs | 微信小游戏适配 |

## 道具系统

游戏包含4种道具，会定时在地图上生成，敌人死亡也有30%概率掉落：

| 道具 | 颜色 | 效果 | 持续时间 |
|------|------|------|---------|
| 速度提升 | 蓝色 | 移动速度×1.5 | 10秒 |
| 伤害提升 | 红色 | 子弹伤害+20 | 10秒 |
| 血量恢复 | 绿色 | 恢复50点HP | 即时 |
| 护甲 | 金色 | 无敌保护 | 8秒 |

道具特性：
- 菱形外观，带浮动动画
- 15秒后自动消失（消失前会闪烁）
- 拾取时显示提示文字

## 使用步骤

### 方式一：一键设置（推荐）

1. 打开 Unity Hub → 新建 → 2D 模板
2. 将 `unity-scripts/` 目录下所有文件复制到 `Assets/Scripts/`（包括 Editor 文件夹）
3. 等待 Unity 编译完成
4. 点击菜单：**坦克大战 → 一键设置项目**
5. 自动创建 Tags、Prefabs、UI、场景配置
6. 点击 Play 测试

### 方式二：手动设置
1. 打开 Unity Hub
2. 新建项目 → 选择 **2D (URP)** 或 **2D** 模板
3. Unity 版本：推荐 **2021.3 LTS** 或更高

### 2. 导入脚本
将此目录下所有 `.cs` 文件复制到 Unity 项目的 `Assets/Scripts/` 目录

### 3. 创建 Tags
在 Unity 中创建以下 Tags（Edit → Project Settings → Tags and Layers）：
- Player
- Enemy
- Wall
- Bullet
- Base

### 4. 创建 Prefabs

#### PlayerTank
1. 创建空物体，命名 `PlayerTank`
2. 添加 `SpriteRenderer`（使用方形 Sprite）
3. 添加 `BoxCollider2D`
4. 添加 `Rigidbody2D`（Body Type 设为 Kinematic）
5. 添加 `PlayerTank.cs` 脚本
6. Tag 设为 `Player`
7. 拖到 Project 窗口保存为 Prefab

#### EnemyTank
1. 创建空物体，命名 `EnemyTank`
2. 添加 `SpriteRenderer`
3. 添加 `BoxCollider2D`
4. 添加 `Rigidbody2D`（Kinematic）
5. 添加 `EnemyTank.cs` 脚本
6. Tag 设为 `Enemy`
7. 保存为 Prefab

#### BossTank
1. 复制 EnemyTank Prefab
2. 重命名为 `BossTank`
3. 在 EnemyTank 组件中勾选 `isBoss`
4. 保存

#### Bullet
1. 创建空物体，命名 `Bullet`
2. 添加 `SpriteRenderer`（小圆形）
3. 添加 `CircleCollider2D`（勾选 **Is Trigger**）
4. 添加 `Bullet.cs` 脚本
5. Tag 设为 `Bullet`
6. 保存为 Prefab

#### Wall
1. 创建空物体，命名 `Wall`
2. 添加 `SpriteRenderer`（方形）
3. 添加 `BoxCollider2D`
4. 添加 `Wall.cs` 脚本
5. Tag 设为 `Wall`
6. 保存为 Prefab

#### Base
1. 创建空物体，命名 `Base`
2. 添加 `SpriteRenderer`（方形，稍大）
3. 添加 `BoxCollider2D`
4. 添加 `Base.cs` 脚本
5. Tag 设为 `Base`
6. 保存为 Prefab

### 5. 创建 UI

1. 创建 Canvas（UI → Canvas）
2. Canvas Scaler 设置：
   - UI Scale Mode: `Scale With Screen Size`
   - Reference Resolution: `750 x 1334`
   - Match: `0.5`

3. 添加 UI 元素：

**顶部状态栏（TopBar）**
- levelText (Text): 显示 "LV.1"
- livesText (Text): 显示 "♥ ♥ ♥"
- scoreText (Text): 显示分数
- hpSlider (Slider): 血条
- enemyCountText (Text): 显示敌人数量（可选）

**菜单面板（MenuPanel）**
- titleText (Text): "坦克大战"
- startButton (Button): "开始游戏"

**游戏结束面板（GameOverPanel）**
- Text: "GAME OVER"
- gameOverScoreText (Text): 显示得分
- restartButton (Button): "重新开始"

**胜利面板（VictoryPanel）**
- Text: "VICTORY!"
- victoryScoreText (Text): 显示得分
- victoryRestartButton (Button): "再来一局"

**关卡过渡面板（LevelTransitionPanel）**
- levelTransitionText (Text): "LEVEL 1"

**控制面板（ControlPanel）**
- 方向键按钮: upBtn, downBtn, leftBtn, rightBtn（十字布局）

4. 创建 UIManager 物体，添加 `UIManager.cs` 脚本并关联所有 UI 引用

5. 创建 TouchController 物体，添加 `TouchController.cs` 脚本并关联方向键按钮

### 6. 设置 GameManager

1. 创建空物体 `GameManager`
2. 添加 `GameManager.cs` 脚本
3. 添加 `WXAdapter.cs` 脚本
4. 在 Inspector 中拖拽关联：
   - 所有 Prefab 引用
   - 所有 UI 引用

### 7. 导出微信小游戏

1. 安装 [微信小游戏 Unity SDK](https://github.com/nicecodeclub/nicecode-minigame-unity-sdk)
2. 菜单：微信小游戏 → 转换小游戏
3. 填写 AppID
4. 点击导出
5. 用微信开发者工具打开导出目录

## 关卡配置

| 关卡 | 敌人数 | Boss血量 |
|------|--------|---------|
| 1 | 5 | 300 |
| 2 | 7 | 400 |
| 3 | 9 | 500 |
| 4 | 11 | 600 |
| 5 | 13 | 800 |

## 游戏特性

- ✅ 自动射击（无需手动开火）
- ✅ 方向键居中布局
- ✅ 5关卡 + Boss 系统
- ✅ 护盾保护（重生后3秒）
- ✅ 可破坏/不可破坏墙壁
- ✅ 基地保护机制
- ✅ 道具系统（速度/伤害/血量/护甲）
- ✅ 敌人掉落道具
- ✅ 道具拾取提示

## 测试步骤

### Unity 编辑器测试

1. 完成一键设置后，点击 Unity 顶部的 **Play** 按钮
2. 在 Game 窗口中点击 **"开始游戏"** 按钮
3. 测试方向键控制：
   - 点击 ▲ 按钮：坦克向上移动
   - 点击 ▼ 按钮：坦克向下移动
   - 点击 ◀ 按钮：坦克向左移动
   - 点击 ▶ 按钮：坦克向右移动
   - 松开按钮：坦克停止移动
4. 验证自动射击：坦克会自动发射子弹
5. 验证敌人生成：敌人会从顶部生成并移动
6. 验证碰撞：子弹击中墙壁/敌人会消失
7. 验证 Boss：消灭所有普通敌人后 Boss 出现
8. 验证关卡：击败 Boss 进入下一关

### 微信开发者工具测试

1. 安装微信小游戏 Unity SDK
2. Unity 菜单：**微信小游戏 → 导出**
3. 打开微信开发者工具
4. 导入导出的项目目录
5. 点击 **编译** 按钮
6. 在模拟器中测试：
   - 点击屏幕上的"开始游戏"
   - 测试方向键是否正常响应
   - 验证触摸操作流畅度
7. 点击 **预览** 生成二维码
8. 用微信扫码在真机上测试

### 常见问题排查

| 问题 | 解决方案 |
|------|---------|
| 点击按钮无反应 | 检查 EventSystem 是否存在 |
| 坦克不移动 | 检查 TouchController 的按钮引用 |
| 子弹不发射 | 检查 GameManager 的 bulletPrefab |
| 敌人不生成 | 检查 GameManager 的 enemyPrefab |
| 微信预览黑屏 | Player Settings → WebGL → Compression: Disabled |

## 注意事项

1. Collider2D 的 Is Trigger 设置：
   - Bullet: ✅ 勾选
   - 其他: ❌ 不勾选

2. Rigidbody2D 设置：
   - Body Type: Kinematic（所有物体）
   - 这样可以使用代码控制移动，同时支持碰撞检测

3. 微信小游戏导出前：
   - Player Settings → WebGL → Compression Format: Disabled
   - 关闭 Development Build
