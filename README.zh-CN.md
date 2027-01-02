# Ark-Sim

[English](README.md)

A simulation tool for Arknights that was designed for running multiple threads in short time.

离线跑明日方舟的战斗。分两块：

| 目录 | 是什么 | 现在能做什么 |
|---|---|---|
| `native/` | 原版引擎的离线外壳。加载你自己客户端里的战斗代码，没有窗口 | 完整打一局、成批打、自动找方案、查关卡和干员数据、逐帧记录、给 AI 用的 MCP 接口 |
| `engine/` | C# 战斗核心，对着原版一个函数一个函数翻的 | 能编译，能用自己录的样本逐函数核对。**还不能单独打完一局** |
| `tools/gamefiles.py` | 读客户端资源包，`native/prepare.py` 要用 | |

要打关、要数据，用 `native/`，从 [native/README.md](native/README.zh-CN.md) 开始。

这里没有游戏文件、资源包、录像和样本。运行目录要用你自己装的客户端生成。

脚本输出、命令行帮助、日志和 MCP 回复默认英文。要中文，给任何脚本加 `--lang zh`，或者设环境变量 `ARKSIM_LANG=zh`（C# 核对程序只认环境变量）。干员写中文名、英文名、编号都行。

## 快速开始（Windows）

1. 备好 `unity-2021.3.39f1.zip`（标准 Unity 2021.3.39f1 的 Windows 运行文件，里面要有 `UnityPlayer.dll`、`globalgamemanagers`、`level0`），放到 `native/`。
2. 编译 `arksim.exe`。要 mingw-w64，Linux、WSL、MSYS2 都行：把 `native/third_party.zip` 解到 `native/third_party/`，跑 `native/build.sh`。
3. 关掉游戏，生成运行目录（约 400 MB），再自检：

```
pip install UnityPy lz4
python native\prepare.py "D:\…\Arknights\Arknights_Data"
python native\arksim.py selftest
python native\arksim.py run native\examples\0-8.json
```

## 对过什么

- `native/` 和实机录像逐字节比过 53 局、142568 帧，全同。录像不公开，所以 `arksim.py check` 在这里跑不了。
- 代码只对过一个客户端版本：`GameAssembly.dll` 的 SHA-256 是 `814b3bc4344cc46df5d1e0b5817acb41510f46d22e611c509688e9829e660c81`。`prepare.py` 跑完会打印你那份的。不一样的话，战斗大多照样能跑（代码按名字找），`engine/tools/sample.py` 录样本会对不上地址。游戏更新后怎么办，见 `native/README.md` 末尾。
- 和实机比对时留意帧号：录像里部署的帧要加 1 才是这里的 `tick`，技能不用加。

## 没放的

- 约 120 个会碰到反作弊保护字段的函数，只有签名，函数体是 `throw new NoImpl(…)`，名单在 `engine/notes/protected.tsv`。属性计算等都在里面，所以 `engine/` 现在不能单独打完一局。请不要把它们补进来提交。
- 反编译和反汇编文本、录像、样本。
- 技能的技力、持续时间和干员基础属性在客户端里也有保护，引擎不读。第一次查资料时 `native/tables.py` 会去下载公开数据表补上，战斗本身用不着它。

## 规矩

- 只读客户端文件，不碰游戏进程，不加载 SDK 和反作弊，引擎不联网（只有 `native/levels.py`、`native/tables.py` 会下载公开数据）。不要和游戏同时开。
- 不要把游戏文件或 `native/run/` 传到任何地方。
-~~显然你做了我也没有任何办法，哈哈~~

## 许可证

`native/src/trace/` 改自 battle_inspector（GPL-3.0-or-later），编出来的整个程序也按它，全文见 [LICENSE-GPL-3.txt](LICENSE-GPL-3.txt)。MinHook 是 BSD-2，nlohmann/json 是 MIT，文本在 `native/third_party.zip` 里。

非官方项目，和鹰角网络无关。明日方舟的名称、数据和素材归鹰角网络所有。
