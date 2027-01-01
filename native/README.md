# Offline original engine

[中文](README.zh-CN.md)

A standard Unity 2021.3.39f1 engine that loads the game's own `GameAssembly.dll` and assets. No window, no GPU, no network; it only runs battles.
Because it runs the game's code, every operator, enemy and stage works. It was compared byte for byte with 53 recordings from the real client (142,568 frames, all identical).

## Install once

You need `unity-2021.3.39f1.zip` (the standard Unity player files, officially signed by Unity) in this folder, an installed game, and Python with UnityPy and lz4 (`pip install UnityPy lz4`).

```
python native\prepare.py "D:\…\Arknights\Arknights_Data"
```

This creates `run/`, about 400 MB. After that any Python 3.10 or later works, with no third-party packages. Run the self-test first:

```
python native\arksim.py selftest
```

It compares 25 battles, field by field, with stored results: once playing each from the start, and once using snapshots. If snapshots do not work on your machine they are switched off automatically. Results stay correct, just slower.

## Usage

```
python native\arksim.py run native\examples\0-8.json          play one battle
python native\arksim.py run plans.jsonl -j 8 -o results.jsonl  one plan per line, 8 processes
python native\arksim.py bench 200                             measure speed
python native\arksim.py check -j 4                            compare with real client recordings (not public, so not usable here)
python native\solve.py 1-7 -n 2                               search for a small-squad strategy; --roster for your own operators
python native\solve.py --all main_0 -n 3 -o plans             search every main stage whose id starts with main_0 and print a table; can be resumed
python native\levels.py a001_06 act12side                     download maps of past events that are no longer in the client
python native\update.py save                                  store the current game data; run update.py after a game update to list what changed
python native\mcp_server.py                                   interface for AI clients (MCP)
```

Without `-j` the process count follows your physical cores and free memory. Each process takes about 1.5 GB. Memory grows slowly as it meets more operators, and the process is replaced when it grows too far. Startup takes a few seconds to ten seconds, then the same process is reused. If it crashes, a new one takes over and the log stays in `logs/`.

To connect an AI client, use `python` as the command and the full path of `mcp_server.py` as the argument. For example, in `config.toml`:

```toml
[mcp_servers.arksim]
command = "python"
args = ['D:\ArkSim\native\mcp_server.py']
tool_timeout_sec = 1800
```

## Writing a plan

```json
{"id": "anything", "stage": "main_00-08", "seed": 1,
 "squad": [{"id": "char_103_angel", "evolve": 2, "level": 90, "potential": 5, "favor_phase": 100, "skill_index": 2, "skill_level": 10}],
 "actions": [
   {"op": "deploy", "unit": "char_103_angel", "row": 1, "col": 5, "direction": "UP", "at": {"cost": 14}},
   {"op": "skill", "unit": "char_103_angel", "auto": true},
   {"op": "withdraw", "unit": "char_103_angel", "at": {"kills": 30}}],
 "stop": {"leak": 1, "tick": 9000}, "inspect": [600], "detail": "full"}
```

- Coordinates start at 0. Rows go bottom to top, columns left to right. 30 frames = 1 second.
- `actions` run in order; each step waits until the previous one succeeded. Every condition in `at` must hold: `tick after cost kills spawned leaks gain` (`gain` is how much DP has been gained since the previous step finished). Skills with `auto` do not queue; they fire whenever ready. If several summons share a name, skills and withdrawals apply to all of them.
- `seed` defaults to 1. The same plan with the same seed gives the same result, alone or in a batch. The real game uses a new seed every time, so try a final plan with several seeds.
- `inputs`: actions on exact frames, as in a recording task. Ones that could not be done are listed in `rejected`.
- Modules: `"module": "uniequip_002_angel", "module_level": 3`.
- `busy: true` (with `auto`): only use the skill while this operator is attacking or healing, so it is not wasted.
- `{"op": "hold", "unit": …}`: from this step on, keep that unit's `auto` skill. `{"op": "free", "unit": …}`: resume. Only useful for manual skills.
- `"stop": {"empty": true}`: stop once all actions are done and none of your units are left on the field. The result is `EMPTY`.
- Maps of past events and old contracts are gone from the client. Fetch them into `levels/` with `levels.py`; `stage` then takes the usual id (for old contracts, the map name, such as `obt/rune/level_rune_08-01`).
- Your own stages: set `stage` to the path of a `.json` file in the game's level format (exported with `{"op":"level"}` or from elsewhere). `difficulty` can be `NORMAL FOUR_STAR SIX_STAR`. It works without a scene, since tiles are built from the map data; 0-8, 4-4 and 15-16 give the same results as with their original scenes.
- Contingency Contract: set `stage` to a past contract id (`level_recalrune_01-01`; look them up with `contracts`) and `runes` to contract ids. The original rules apply: one per group, and required groups use their first entry if you leave them out. The result lists the active `runes` and the `score`.
- For a new contract season: the map arrives with the game update, `stage` can point straight at the map file (`Obt/…/level_…`), and `runes` can contain your own entries: `{"key": "enemy_attribute_mul", "blackboard": [{"key": "max_hp", "value": 2}], "selector": {…}}`.
- `detail: full` lists every hit, heal and kill; `detail: foes` only gives each enemy's fate; `paths: true` gives the tiles and frames each enemy went through.
- For testing only: `set_cost`, `set_life`, `fill_sp`.

In the result, `result` is WIN, LOSE, LEAK (stopped on a leak), TICK (stopped on time) or ERROR. `units` has damage, healing, damage taken, kills and skill uses per operator; `events` is the timeline; `not_done` lists steps that never happened. If `engine_errors` is not empty the engine reported an error and that battle should not be trusted.

## Engine process interface

`run\arksim.exe` with the environment variable `ARK_SERVE=1`: one JSON request per line on stdin, one result per line on stdout.

| Request | What it does |
|---|---|
| `{plan}` | Play one battle |
| `{"op":"batch", shared fields, "plans":[…]}` | Play a batch. Plans are sorted and shared openings are played only once. Match results by id; the order is not fixed |
| `{"op":"stages","match":"0-"}` `{"op":"operators"}` `{"op":"enemies"}` | Lists |
| `{"op":"contracts"}` | Past Contingency Contract stages and all their contracts |
| `{"op":"level","stage":"main_00-08"}` | Full stage data: map, routes, waves |
| `{"op":"table","name":"character","key":"char_103_angel"}` | Raw tables: character skill range token equip |
| `{"op":"quit"}` | Quit |

If you talk to the process directly, anti-cheat protected numbers (SP, durations, base stats) are missing from the answers. The Python side fills them in through `tables.py`.

Other environment variables: `ARK_LOG` is the log file, `ARK_ENGINELOG` is where the engine log goes (must match `-logFile`), `ARK_FULL=1` keeps the full main loop (slow; used to check that trimming it changes nothing), `ARK_NOFORK=1` disables snapshots.

## How it works

- `src/host.cpp`: process entry. Loads the engine, adds the four interfaces the standard engine lacks, rewrites asset bundles to standard compression in `run/cache`, makes every network call fail, keeps player prefs out of the registry, and fixes the screen at 1280×720 (the rules for which way enemies face use the screen size).
- `src/plan.cpp`: the steps from startup to battle, in the original order.
- `src/battle.cpp`: turns a plan into the original squad and launch parameters. Reads stage files, and builds tiles from data when there is no scene (the same entry the original keeps for AI training).
- `src/loop.cpp`: trimming. Of more than a hundred main loop items only the dozen or so that affect battles are kept. UI, sound, voice, particles, shadows, damage numbers and health bars are skipped. Poses are only computed for units without baked data, and baked mount points only when something asks for them. Attack, hit and projectile trail effects are skipped; the rest are kept because some shields and traps depend on them, and they end on game time.
- `src/phys.cpp`: avoids pointless pairs in 2D physics. Attack ranges only take part in collision if they have trigger scripts, and the engine's own rules are asked before two objects are paired.
- `src/talk.cpp`: dialogue during a battle counts as clicked through at once, without costing a frame. Script commands that affect the battle still run. All stories count as already seen.
- `src/play.cpp`: carries out the plan and records the result.
- `src/jobs.cpp`: interface, task list, plan sorting and forking.
- `src/state.cpp`: snapshots. Restores the whole process memory to the moment of saving, in about 30 ms.
- `src/rec.cpp`, `src/trace/`: frame by frame recording in the same format as real client recordings.
- `src/grab.cpp`: records function samples for `engine/tools/Check`.
- `src/query.cpp`: data queries.

Build with `build.sh` (mingw-w64, statically linked); the output is `bin/arksim.exe`.

## After a game update

0. Ideally, save the data before updating (`update.py save`).
1. Close the game, run `prepare.py` again, then `selftest`, then `update.py` to see new operators, new stages and changed numbers.
2. If `selftest` results changed, the game most likely changed numbers or stages. Look at which battles differ. Once you are sure the update caused it, store the new baseline with `run examples\selftest.jsonl -o examples\selftest_expect.jsonl`.
3. If it does not start, or reports a missing class, method or field, the game's code changed. `src/` mostly looks things up by name, so find the new name in a dump of the new version. The addresses inside the engine (`GarbageCollectSharedAssets` in `host.cpp`, `b2BroadPhase::QueryCallback` in `phys.cpp`) follow the Unity version. `grab.cpp` also has a few fixed addresses in `GameAssembly.dll`; they only matter for recording samples.
4. If the engine version changed (`UnityPlayer.dll` is no longer 2021.3.39f1), you need the matching standard Unity files, and the hash and the `Camera` and `PlayerSettings` handling in `prepare.py` must be checked again.

## Rules

- The game folder is read-only. Do not give game files or `run/` to anyone.
- Game plugins (SDK, anti-cheat, crash reporting) are neither copied nor loaded, and the game process is never touched. **Do not run this while the game is open**; `arksim.py` refuses to start if it is.
- If your antivirus blocks it, stop and work out why before you allow it.
