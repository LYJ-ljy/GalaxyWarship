# 🚀 GalaxyWarship — 银河战舰

> 一款基于 Unity 开发的 2D 竖版射击游戏

## 🎮 游戏简介

银河战舰是一款快节奏的 2D 竖版射击游戏。玩家操控己方战机，在屏幕底部迎战从上方不断来袭的敌方战机。在限定的倒计时内，消灭足够数量的敌机即可获得胜利！

## 🎯 游戏规则

| 项目 | 说明 |
|------|------|
| **胜利条件** | 倒计时结束前击杀 10 架敌机 |
| **失败条件** | 倒计时归零时击杀数不足，或被敌机子弹击中 |
| **操作方式** | WSAD 移动战机，鼠标左键发射子弹 |

## 🕹️ 操作说明

| 按键 | 功能 |
|------|------|
| `W` / `S` | 上下移动 |
| `A` / `D` | 左右移动 |
| 鼠标左键 | 发射子弹 |

## 🏗️ 项目结构

```
GalaxyWarship/
├── Assets/
│   ├── Scripts/          # C# 游戏脚本
│   │   ├── GameManagerCore.cs    # 全局游戏管理器（单例）
│   │   ├── PlayerMovement.cs     # 玩家战机控制
│   │   ├── EnemySpawner.cs       # 敌机生成器
│   │   ├── EnemyShoot.cs         # 敌机射击逻辑
│   │   ├── BulletMovement.cs     # 子弹飞行控制
│   │   ├── BulletCollision.cs    # 子弹碰撞检测
│   │   ├── UIManager_Start.cs    # 开始界面
│   │   ├── UIManager_Victory.cs  # 胜利界面
│   │   └── UIManager_Failure.cs  # 失败界面
│   ├── Scenes/            # 游戏场景
│   │   ├── UIStart.unity         # 开始场景
│   │   ├── GameScene.unity       # 游戏主场景
│   │   ├── UIVictory.unity       # 胜利场景
│   │   └── UIFailure.unity       # 失败场景
│   ├── Prefabs/           # 预制体（战机、子弹、特效等）
│   └── Materials/         # 材质资源
├── Packages/              # Unity 包依赖
├── ProjectSettings/       # Unity 项目设置
└── README.md
```

## 🧩 核心脚本说明

| 脚本 | 功能 |
|------|------|
| `GameManagerCore` | 全局游戏管理器（单例模式），管理击杀计数、倒计时、胜负判定与场景跳转 |
| `PlayerMovement` | 玩家战机控制：WSAD 移动 + 鼠标左键发射子弹，带边界限制 |
| `EnemySpawner` | 敌机生成器：协程定时在屏幕顶部随机位置生成敌机 |
| `EnemyShoot` | 敌机射击：每隔 1.5 秒向下方发射子弹 |
| `BulletMovement` | 子弹飞行：支持指定方向（上/下），超出最大飞行距离自动销毁 |
| `BulletCollision` | 子弹碰撞：检测命中并生成爆炸特效，调用击杀计数或失败逻辑 |

## 🔧 开发环境

- **引擎**: Unity 2022.3 LTS
- **语言**: C#
- **渲染**: 2D (Sprite Renderer)
- **UI**: TextMeshPro
- **依赖包**:
  - `com.unity.2d.animation`
  - `com.unity.2d.pixel-perfect`
  - `com.unity.2d.spriteshape`
  - `com.unity.2d.tilemap`
  - `com.unity.timeline`

## 🚀 快速开始

1. 克隆仓库
   ```bash
   git clone https://github.com/LYJ-ljy/GalaxyWarship.git
   ```

2. 使用 **Unity Hub** 打开项目，选择 `GalaxyWarship` 文件夹

3. 在 Unity 编辑器中打开 `Assets/Scenes/UIStart.unity` 场景

4. 点击运行即可开始游戏

## 📄 许可证

本项目仅用于学习与展示目的。

---

*Created by [LYJ](https://github.com/LYJ-ljy)*
