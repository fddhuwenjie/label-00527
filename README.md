# 坦克大战 - Unity 微信小游戏

## 项目说明

使用 Unity 开发的经典坦克大战微信小游戏，包含 Boss 战系统和道具系统。

## 技术栈

- Unity 2021.3 LTS
- C# 脚本
- 微信小游戏 SDK

## 快速开始

### 方式一：使用完整项目（推荐）

1. 用 Unity Hub 打开 `TankBattle-Unity/` 文件夹
2. Unity 版本：2021.3 LTS 或更高
3. 在 Unity 菜单点击：**坦克大战 → 一键设置项目**
4. 等待自动创建完成
5. 点击 Play 测试游戏

### 方式二：导入脚本到现有项目

1. 创建 Unity 项目（2D 模板）
2. 将 `unity-scripts/` 下所有文件复制到 `Assets/Scripts/`
3. 在 Unity 菜单点击：**坦克大战 → 一键设置项目**
4. 点击 Play 测试游戏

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

## 道具系统

| 道具 | 颜色 | 效果 | 持续时间 |
|------|------|------|---------|
| 速度提升 | 蓝色 | 移动速度×1.5 | 10秒 |
| 伤害提升 | 红色 | 子弹伤害+20 | 10秒 |
| 血量恢复 | 绿色 | 恢复50点HP | 即时 |
| 护甲 | 金色 | 无敌保护 | 8秒 |

## 关卡配置

| 关卡 | 敌人数 | Boss血量 |
|------|--------|---------|
| 1 | 5 | 300 |
| 2 | 7 | 400 |
| 3 | 9 | 500 |
| 4 | 11 | 600 |
| 5 | 13 | 800 |


## 项目结构

```
527/
├── TankBattle-Unity/  # 完整Unity项目
│   ├── Assets/
│   │   ├── Scripts/   # 游戏脚本
│   │   ├── Prefabs/   # 预制体（自动生成）
│   │   ├── Sprites/   # 精灵图（自动生成）
│   │   └── Scenes/    # 场景
│   ├── Packages/
│   └── ProjectSettings/
├── unity-scripts/     # 独立脚本（可复制到其他项目）
│   ├── GameManager.cs
│   ├── PlayerTank.cs
│   ├── EnemyTank.cs
│   ├── Item.cs        # 道具系统
│   ├── Bullet.cs
│   ├── UIManager.cs
│   ├── TouchController.cs
│   ├── Wall.cs
│   ├── Base.cs
│   ├── WXAdapter.cs
│   └── Editor/
│       └── AutoSetup.cs
├── docs/              # 设计文档
└── README.md
```

## 导出微信小游戏

### 第一步：安装转换插件

插件已下载到项目根目录：`wechat-unity-plugin.unitypackage`（约 37MB）

1. 打开 Unity，加载 `TankBattle-Unity` 项目
2. 菜单：**Assets → Import Package → Custom Package...**
3. 选择项目根目录下的 `wechat-unity-plugin.unitypackage`
4. 点击 **Import**，等待导入完成

### 第二步：转换 WebGL 为小游戏

1. 确保已执行 `./export.sh` 完成 WebGL 构建（输出在 `TankBattle-Unity/WebGLBuild/`）
2. Unity 菜单：**微信小游戏 → 转换微信小游戏**
3. 选择 WebGL 输出目录：`TankBattle-Unity/WebGLBuild`
4. 填写小游戏 AppID（可点「使用测试号」）
5. 点击 **导出 WebGL 并转换为小游戏**

### 第三步：在微信开发者工具中运行

1. 打开微信开发者工具
2. 选择「小游戏」→ 导入项目
3. 选择转换后的输出目录
4. 勾选「不校验合法域名」
5. 点击编译即可预览
