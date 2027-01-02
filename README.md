# Ark-Sim

A simulation tool for Arknights that was designed for running multiple threads in short time.

[中文](README.zh-CN.md)

Runs Arknights battles offline. There are two parts:

| Folder | What it is | What works today |
|---|---|---|
| `native/` | An offline host for the original engine. It loads the battle code from your own game client, with no window | Play a full battle, run batches, search for small-squad strategies, query stages and operators, record frame by frame, MCP server for AI clients |
| `engine/` | A C# battle core, translated from the original function by function | Compiles, and can be checked function by function against samples you record yourself. **It cannot finish a battle on its own yet** |
| `tools/gamefiles.py` | Reads the client's asset bundles; needed by `native/prepare.py` | |

If you want to run stages or read data, use `native/` and start with [native/README.md](native/README.md).

There are no game files, asset bundles, recordings or samples here. You generate the run folder from your own installed client.

The documentation and code comments are in English. Script output, command line help, logs and MCP replies are in English by default; add `--lang zh` to any script, or set the environment variable `ARKSIM_LANG=zh`, for Chinese (the C# checker reads the variable only). Stage names, enemy names and skill descriptions come from your own game client, so they stay in its language; operators can be written with their English or Chinese name, or their id.

## Quick start (Windows)

1. Get `unity-2021.3.39f1.zip` (the standard Unity 2021.3.39f1 Windows player files; it must contain `UnityPlayer.dll`, `globalgamemanagers` and `level0`) and put it in `native/`.
2. Build `arksim.exe`. You need mingw-w64 on Linux, WSL or MSYS2: unpack `native/third_party.zip` into `native/third_party/`, then run `native/build.sh`.
3. Close the game, generate the run folder (about 400 MB), then run the self-test:

```
pip install UnityPy lz4
python native\prepare.py "D:\…\Arknights\Arknights_Data"
python native\arksim.py selftest
python native\arksim.py run native\examples\0-8.json
```

## What has been verified

- `native/` was compared byte for byte with 53 recordings from the real client (142,568 frames): all identical. The recordings are not public, so `arksim.py check` does not work here.
- Only one client version has been checked: `GameAssembly.dll` with SHA-256 `814b3bc4344cc46df5d1e0b5817acb41510f46d22e611c509688e9829e660c81`. `prepare.py` prints yours when it finishes. With a different version, battles will mostly still run because the code looks things up by name, but `engine/tools/sample.py` will not match the addresses. See the end of `native/README.md` for what to do after a game update.
- Watch the frame numbers when you compare with the real client: a deployment at frame N in a recording is `tick` N+1 here. Skills need no offset.

## What is left out

- About 120 functions that touch fields protected by the game's anti-cheat. Only their signatures are here; the bodies are `throw new NoImpl(…)`, and the list is in `engine/notes/protected.tsv`. Attribute calculation is among them, which is why `engine/` cannot finish a battle on its own. Please do not submit them.
- Decompiled or disassembled text, recordings and samples.
- SP costs, skill durations and base operator stats are also protected in the client, so the engine does not read them. The first time you query data, `native/tables.py` downloads public data tables to fill them in. Battles themselves do not need it.

## Rules

- Client files are only read. The game process is never touched, the SDK and anti-cheat are not loaded, and the engine does not use the network (only `native/levels.py` and `native/tables.py` download public data). Do not run it while the game is open.
- Do not upload game files or `native/run/` anywhere.
-~~Can't stop you if you did anyway lol~~

## License

`native/src/trace/` is derived from battle_inspector (GPL-3.0-or-later), so the compiled program as a whole is under the same license. Full text in [LICENSE-GPL-3.txt](LICENSE-GPL-3.txt). MinHook is BSD-2 and nlohmann/json is MIT; their license texts are in `native/third_party.zip`.

This is an unofficial project with no connection to Hypergryph. The Arknights name, data and assets belong to Hypergryph.
