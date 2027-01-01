"""Prepare the run folder of the offline original engine (run/). Run again after a game update.

Usage: python prepare.py [the game's Arknights_Data folder]
Needs UnityPy and lz4.
The game folder is only read, never written to. Game plugins (SDK, anti-cheat and so on) are not copied, and the engine does not load them.
"""
import hashlib
import json
import shutil
import sys
import zipfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / "tools"))
from lang import EN  # noqa: E402
import gamefiles  # noqa: E402  import it first, so UnityPy understands the game's compression format
import UnityPy  # noqa: E402
from UnityPy.helpers.Tpk import get_typetree_node  # noqa: E402

GAME = Path(sys.argv[1]) if len(sys.argv) > 1 else gamefiles.GAME
RUN = HERE / "run"
DATA = RUN / "arksim_Data"
RUNTIME = HERE / "unity-2021.3.39f1.zip"  # The standard Unity player files
UNITY_SHA256 = "39ed3fd4fd1a86c34bf964c64b41671af487ead7e0041107e52c9345bad9a432"


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while block := f.read(1 << 20):
            h.update(block)
    return h.hexdigest()


def assets(path_or_bytes):
    return list(UnityPy.load(path_or_bytes).files.values())[0]


def main():
    for old in (RUN, HERE / "cache_info"):
        shutil.rmtree(old, ignore_errors=True)
    DATA.mkdir(parents=True)
    template = {}
    with zipfile.ZipFile(RUNTIME) as z:
        for name in z.namelist():
            base = name.rsplit("/", 1)[-1]
            if base == "UnityPlayer.dll":
                blob = z.read(name)
                assert hashlib.sha256(blob).hexdigest() == UNITY_SHA256, ("the Unity runtime file is not the expected one" if EN else "Unity 运行文件不对")
                (RUN / base).write_bytes(blob)
            elif base in ("globalgamemanagers", "level0"):
                template[base] = z.read(name)
    for name in ("GameAssembly.dll", "baselib.dll"):
        shutil.copyfile(GAME.parent / name, RUN / name)
    shutil.copyfile(HERE / "bin" / "arksim.exe", RUN / "arksim.exe")

    # Built-in data copied as is
    for p in sorted(GAME.iterdir()):
        if p.name in ("Plugins", "StreamingAssets", "PersistentData", "boot.config", "RuntimeInitializeOnLoads.json", "level0", "globalgamemanagers"):
            continue
        if p.is_dir():
            if p.name in ("Resources", "il2cpp_data"):
                shutil.copytree(p, DATA / p.name)
        elif p.name.startswith(("level", "sharedassets", "resources", "globalgamemanagers")) or p.name in ("ScriptingAssemblies.json", "app.info"):
            shutil.copyfile(p, DATA / p.name)
    (DATA / "RuntimeInitializeOnLoads.json").write_text('{"root":[]}')
    (DATA / "boot.config").write_text("wait-for-native-debugger=0\nhdr-display-enabled=0\ngc-max-time-slice=0\n")
    (DATA / "level0").write_bytes(template["level0"])

    # The game changed the layout of PlayerSettings; use the standard one
    game, plain = assets(str(GAME / "globalgamemanagers")), assets(template["globalgamemanagers"])
    pick = lambda f: next(o for o in f.objects.values() if o.type.name == "PlayerSettings")
    old, new = pick(game), pick(plain)
    old.set_raw_data(new.get_raw_data())
    old.serialized_type.old_type_hash = new.serialized_type.old_type_hash
    # No audio: without a sound thread, saving and restoring is safe
    sound = next(o for o in game.objects.values() if o.type.name == "AudioManager")
    layout = get_typetree_node(sound.class_id, (2021, 3, 39, 1))
    sound.save_typetree(dict(sound.read_typetree(nodes=layout), m_DisableAudio=True), nodes=layout)
    (DATA / "globalgamemanagers").write_bytes(game.save())

    # The game added three fields to Camera; remove them
    common = next((GAME / "StreamingAssets/AB/Windows/battle").glob("[[]pack]common.*.ab"))
    layout = next(t.node for a in UnityPy.load(common.read_bytes()).assets for t in a.types if t.class_id == 20 and t.node)
    standard = get_typetree_node(20, (2021, 3, 39, 1))
    for p in sorted(DATA.glob("level*")) + sorted(DATA.glob("sharedassets*.assets")) + [DATA / "resources.assets"]:
        if p.name == "level0":
            continue
        f = assets(str(p))
        cameras = [o for o in f.objects.values() if o.class_id == 20]
        for o in cameras:
            o.save_typetree(o.read_typetree(nodes=layout), nodes=standard)
        if cameras:
            blob = f.save()
            p.write_bytes(blob)

    # The asset folder the engine sees: manifests only, bundles are read from the game folder when needed
    for sub in ("PersistentData/Bundles", "StreamingAssets/AB/Windows"):
        (RUN / "data" / sub).mkdir(parents=True)
        for p in (GAME / sub).iterdir():
            if p.suffix in (".idx", ".json"):
                shutil.copyfile(p, RUN / "data" / sub / p.name)
    (RUN / "game.txt").write_text(str(GAME).replace("\\", "/"), encoding="utf-8")
    info = {"game": sha256(RUN / "GameAssembly.dll"), "unity": sha256(RUN / "UnityPlayer.dll"), "arksim": sha256(RUN / "arksim.exe")}
    (RUN / "build.json").write_text(json.dumps(info, indent=1))
    print(("Ready:" if EN else "准备好了"), RUN)
    print(json.dumps(info, indent=1))


if __name__ == "__main__":
    main()
