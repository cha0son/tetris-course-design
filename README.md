# 俄罗斯方块（C# 课程设计 · 小组作业）

三个人的课程设计：一个用 C# / .NET 10 写的 Windows 窗体俄罗斯方块。

## 1. 运行环境

| 项目 | 要求 |
|---|---|
| 运行时 | .NET 10（LTS） |
| 系统 | Windows 10 / 11 |
| 界面 | Windows 窗体（`net10.0-windows`），无第三方 UI 库 |
| 开发工具 | Visual Studio 2022（17.12+）或 VS Code + C# Dev Kit |

## 2. 构建与运行

```bash
dotnet build 55241013.sln
dotnet run --project Tetris.WinForms

# 单元测试
dotnet test Tetris.Tests/Tetris.Tests.csproj

# 发布（可直接双击的 exe）
dotnet publish Tetris.WinForms/Tetris.WinForms.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

## 3. 操作

| 按键 | 功能 |
|---|---|
| ← / → | 左右移动 |
| ↑ | 旋转 |
| ↓ | 软降 |
| 空格 | 硬降（直接落底） |
| P | 暂停 / 继续 |
| R | 重新开始 |
| Esc | 退出 |

## 4. 功能

- 12 列 × 16 行棋盘，7 种方块，7-bag 随机；
- 移动、旋转（带贴墙纠正）、软降、硬降、重力下落、消行；
- 每消 10 行升一级，下落间隔从 700 ms 递减到 80 ms；
- 分数 = `100 × 一次消除行数`，界面主显示十进制，右上角标注十六进制；
- 侧栏显示下一个方块、分数、等级、行数、最高分；
- 最高分存 XML（`highscore.xml`），启动时自动读取；
- 暂停、重开、游戏结束判定。

**异常处理**：存档不存在按 0 分继续；存档损坏自动备份为 `highscore.xml.broken` 并重置；存档被占用或目录只读时提示但游戏不退出；窗口过小、按键过快都不会崩。

## 5. 项目结构

```
55241013.sln
├─ Tetris.Core/          游戏逻辑（不引用任何界面代码）
│  ├─ TetrominoType.cs   7 种方块
│  ├─ Tetromino.cs       方块形状定义
│  ├─ Piece.cs           方块（移动/旋转返回新对象）
│  ├─ Board.cs           棋盘：碰撞、锁定、消行、克隆
│  ├─ GameState.cs       游戏状态（可深拷贝）
│  ├─ GameEngine.cs      规则：重力、移动、旋转、计分、升级
│  └─ XmlHighScoreRepository.cs  最高分读写
├─ Tetris.WinForms/      界面
│  ├─ MainForm.cs        自绘窗口、棋盘、侧栏、输入
│  ├─ Program.cs         入口
│  └─ Assets/            方块贴图与图标
└─ Tetris.Tests/         单元测试（23 个）
```

## 6. 单元测试

```
dotnet test Tetris.Tests/Tetris.Tests.csproj
```

23 个用例，覆盖碰撞（越墙/越底/重叠）、旋转、消行、消行后下移、单行 100 分、双行 200 分、等级与下落间隔、游戏结束、状态克隆、存档读写与损坏处理。

## 7. 小组分工

| 学号 | 姓名 | 分工 | 贡献比 |
|---|---|---|---|
| 55241013 | 何旭 | 棋盘与方块底层（Board/Piece/Tetromino）、碰撞与旋转、消行算法、代码集成 | 34% |
| 55241016 | 张兆涵 | 规则引擎（重力、落子、计分、等级、暂停、结束判定）与游戏状态 | 33% |
| 55241020 | 余昕洋 | 方块生成（7-bag）、存档模块、单元测试组织与异常场景、README 与演示脚本 | 33% |

> 界面部分由 AI 助手生成初版，三个人共同联调（核对格子位置、调配色、修键盘响应、补暂停与结束遮罩）。

## 8. AI 使用声明

本项目在开发过程中使用了 AI 编程助手辅助，具体见研究报告附录。

## 9. 常见问题

**Q：双击 exe 没反应？**
先确认是 Windows 10/11；如果被杀毒软件拦截，把 exe 加入信任列表再运行。

**Q：最高分没保存？**
检查 exe 所在目录是否可写（右键 → 属性 → 去掉“只读”）；另外如果游戏没结束就退出，是不会保存的。

**Q：分数为什么显示成两个？**
主显示是十进制，右上角的小字是十六进制，两者是同一个数（题目要求用十六进制展示）。

**Q：怎么快速验证异常处理？**
把 highscore.xml 用记事本改成一堆乱码，再启动游戏：程序会自动把它备份成 highscore.xml.broken，然后按 0 分继续。
