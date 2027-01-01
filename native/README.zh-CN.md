# 离线原版引擎

[English](README.md)

标准 Unity 2021.3.39f1 引擎，加载游戏自己的 `GameAssembly.dll` 和资源，没有窗口、没有显卡、不联网，只跑战斗。
因为跑的就是游戏的代码，全部干员、敌人、关卡都能用，和实机录像逐字节比过 53 局（142568 帧，全同）。

## 装一次

需要：`unity-2021.3.39f1.zip`（标准 Unity 运行文件，Unity 官方签名）放在本目录；装好的游戏；带 UnityPy 和 lz4 的 Python（`pip install UnityPy lz4`）。

```
python native\prepare.py "D:\…\Arknights\Arknights_Data"
```

约 400 MB，生成 `run/`。以后用哪个 Python 都行（3.10 以上，不要第三方库）。装好先跑自检：

```
python native\arksim.py selftest
```

它把 25 局的结果和云端跑出来的逐项比较，一遍从头打，一遍用快照。快照在这台机器上要是不能用，会自动关掉：结果照样对，只是慢一些。

## 用

```
python native\arksim.py run native\examples\0-8.json          打一局
python native\arksim.py run 一堆方案.jsonl -j 8 -o 结果.jsonl   一行一个方案，开 8 个进程
python native\arksim.py bench 200                             量速度
python native\arksim.py check -j 4                            和实机录像逐字节核对（录像不公开，这里跑不了）
python native\solve.py 1-7 -n 2                              自动找少人方案，--roster 换成自己的干员
python native\solve.py --all main_0 -n 3 -o 方案             编号 main_0 开头的主线全找一遍，出一张表，中断了可以接着跑
python native\levels.py a001_06 act12side                   取客户端里没有的往期活动图，之后写编号就能打
python native\update.py save                                 把现在的游戏数据存一份；游戏更新后跑 update.py，列出改了什么
python native\mcp_server.py                                   给 AI 用的接口（MCP）
```

不写 `-j` 就按物理核数和空闲内存自动定。每个进程约占 1.5 GB 内存（换过很多干员会慢慢涨，涨多了自动换一个新的），启动几秒到十秒，之后一直用同一个进程；崩了会自动换新的接着跑，日志留在 `logs/`。

接到 AI 客户端：命令写 `python`，参数写 `mcp_server.py` 的完整路径。例如 Codex 的 `config.toml`：

```toml
[mcp_servers.arksim]
command = "python"
args = ['D:\ArkSim\native\mcp_server.py']
tool_timeout_sec = 1800
```

## 方案怎么写

```json
{"id": "随便", "stage": "main_00-08", "seed": 1,
 "squad": [{"id": "char_103_angel", "evolve": 2, "level": 90, "potential": 5, "favor_phase": 100, "skill_index": 2, "skill_level": 10}],
 "actions": [
   {"op": "deploy", "unit": "char_103_angel", "row": 1, "col": 5, "direction": "UP", "at": {"cost": 14}},
   {"op": "skill", "unit": "char_103_angel", "auto": true},
   {"op": "withdraw", "unit": "char_103_angel", "at": {"kills": 30}}],
 "stop": {"leak": 1, "tick": 9000}, "inspect": [600], "detail": "full"}
```

- 坐标从 0 开始，行从下往上，列从左往右。30 帧 = 1 秒。
- `actions` 按顺序做，前一步做成了才轮到下一步。`at` 里的条件全部满足才做：`tick after cost kills spawned leaks gain`（`gain`：从上一步做完起费用又涨了多少）。`auto` 的技能不排队，好了就放。同名的召唤物有几个，技能和撤退就对几个都生效。
- `seed` 不写就是 1。同一个方案、同一个种子，单独打还是成批打，结果都一样。实机每局种子不同，方案定下来要多换几个种子试。
- `inputs`：指定帧做，和录制任务一样，做不成记在 `rejected`。
- 模组：`"module": "uniequip_002_angel", "module_level": 3`。
- `busy: true`（配合 `auto`）：这名干员正在打人或奶人时才放技能，免得空放。
- `{"op": "hold", "unit": …}`：从这一步起，他的 `auto` 技能先留着；`{"op": "free", "unit": …}`：照常放。只对手动技能有用。
- `"stop": {"empty": true}`：该做的都做完、场上一个自己人也没有了就停，结果是 `EMPTY`。
- 往期活动、旧合约的图客户端里已经没有了：用 `levels.py` 取到 `levels/`，`stage` 照写编号（旧合约写地图名，如 `obt/rune/level_rune_08-01`）。
- 自己的关卡：`stage` 写 `….json` 文件的路径，格式和游戏的关卡数据一样（`{"op":"level"}` 导出来的、网上导出的都行）。`difficulty` 可以写 `NORMAL FOUR_STAR SIX_STAR`。没有场景也能打，格子按地图数据现造；0-8、4-4、15-16 和用原场景打的结果逐项相同。
- 危机合约：`stage` 写往期合约关的编号（`level_recalrune_01-01`，用 `contracts` 查），`runes` 写词条编号。规则照原版：同组只能选一条，必选的组不写就用第一条。结果里有实际生效的 `runes` 和 `score`。
- 新合约开了以后：地图文件随游戏更新到本地，`stage` 可以直接写地图文件（`Obt/…/level_…`），`runes` 里可以自己写词条 `{"key": "enemy_attribute_mul", "blackboard": [{"key": "max_hp", "value": 2}], "selector": {…}}`。
- `detail: full` 给出每次伤害、治疗、击倒；`detail: foes` 只给每只怪的下场；`paths: true` 给出每只怪走过的格子和帧。
- 只给测试用的操作：`set_cost`、`set_life`、`fill_sp`。

结果里 `result` 是 WIN LOSE LEAK（漏怪提前停）TICK（到时间提前停）ERROR；`units` 是每名干员的伤害、治疗、承伤、击倒、技能次数；`events` 是过程；`not_done` 是没做成的步骤；`engine_errors` 有内容说明引擎报过错，这一局不可信。

## 引擎进程的接口

`run\arksim.exe`，环境变量 `ARK_SERVE=1`，标准输入一行一个 JSON 请求，标准输出一行一个结果。

| 请求 | 作用 |
|---|---|
| `{方案}` | 打一局 |
| `{"op":"batch", 公共部分, "plans":[…]}` | 打一批。自动排序，开头相同的部分只打一次。结果按 id 对应，先后不定 |
| `{"op":"stages","match":"0-"}` `{"op":"operators"}` `{"op":"enemies"}` | 清单 |
| `{"op":"contracts"}` | 往期危机合约的关卡和全部词条 |
| `{"op":"level","stage":"main_00-08"}` | 关卡的完整数据：地图、路线、波次 |
| `{"op":"table","name":"character","key":"char_103_angel"}` | 原始表：character skill range token equip |
| `{"op":"quit"}` | 退出 |

其他环境变量：`ARK_LOG` 日志，`ARK_ENGINELOG` 引擎日志的位置（要和 `-logFile` 相同），`ARK_FULL=1` 不精简主循环（慢，拿来核对精简有没有影响），`ARK_NOFORK=1` 不用快照。

## 怎么做到的

- `src/host.cpp`：进程入口。加载引擎，补上标准引擎缺的四个接口，资源包换成标准压缩写法放进 `run/cache`，联网调用一律失败，玩家设置不碰注册表，画面固定 1280×720（敌人朝向的规则会用到画面大小）。
- `src/plan.cpp`：从启动到开战的步骤，顺序照原版。
- `src/battle.cpp`：把方案变成原版的编队和开战参数；读关卡文件，没有场景的按数据造格子（原版给 AI 训练留的入口就是这么做的）。
- `src/loop.cpp`：精简。主循环一百多项只留会影响战斗的十几项；界面、声音、语音、粒子、影子、伤害数字、血条不算。模型姿势只给没有烘焙数据的单位算；烘焙好的挂点有人来取才算。出手、命中、弹道拖尾的特效不做，别处的照做（有的护盾、陷阱靠特效判断），做出来的按游戏时间结束。
- `src/phys.cpp`：2D 物理少配无用的对。攻击范围只有挂了触发脚本的才参加碰撞；两个东西要不要管，配对之前先问引擎自己的规则。
- `src/talk.cpp`：战斗里弹出的对话当作玩家马上点完，战斗一帧都不多过；会影响战斗的脚本命令照样执行。剧情当作都看过了。
- `src/play.cpp`：按方案操作，记录结果。
- `src/jobs.cpp`：接口、任务清单、方案排序和分叉。
- `src/state.cpp`：快照。把整个进程的内存恢复到存档那一刻，约 30 毫秒。
- `src/rec.cpp`、`src/trace/`：逐帧记录，格式和实机录像完全一样。
- `src/query.cpp`：查资料。

编译：`build.sh`（mingw-w64，静态链接），成品在 `bin/arksim.exe`。

## 游戏更新以后

0. 更新之前最好存过一份数据（`update.py save`）。
1. 更新完先关掉游戏，重新跑 `prepare.py`，再跑 `selftest`，再跑 `update.py` 看新干员、新关卡和改了的数值。
2. `selftest` 里结果变了，多半是游戏改了数值或者关卡：看差在哪几局，确认是更新造成的，就用 `run examples\selftest.jsonl -o examples\selftest_expect.jsonl` 存成新的标准。
3. 起不来、报"找不到类 / 方法 / 字段"：游戏改了代码。`src/` 里全是按名字找的，照报错的名字去新版 dump 里查改成了什么；只有引擎里的两个地址（`host.cpp` 的 `GarbageCollectSharedAssets`、`phys.cpp` 的 `b2BroadPhase::QueryCallback`）跟着 Unity 版本走。
4. 引擎版本变了（`UnityPlayer.dll` 不再是 2021.3.39f1）：要换对应版本的标准 Unity 运行文件，`prepare.py` 里的哈希和 `Camera`、`PlayerSettings` 的处理要重新核对。

## 规矩

- 游戏目录只读。不要把游戏文件或 `run/` 发给别人。
- 不复制、不加载游戏的插件（SDK、反作弊、崩溃上报），也不碰游戏进程。**不要和游戏同时开**，`arksim.py` 发现游戏开着会拒绝启动。
- 杀毒软件要是拦下，停下来告诉用户，不要自己加白名单。
- `src/trace/` 改自 battle_inspector，GPL-3.0-or-later；MinHook 是 BSD-2；nlohmann/json 是 MIT。没有用 arkrogue 的代码。
