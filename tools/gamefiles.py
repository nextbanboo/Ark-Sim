"""Read the installed game's asset bundles. Read only; never writes to the game folder.

Needs UnityPy and lz4.
Formats, checked against exports/ops-static, ops-batch1 and bake-batch1:
  bundle block   LZ4AK: LZ4 with the token nibbles and the match offset bytes swapped
  *.idx          128 byte signature, then a FlatBuffer: bundles[] and assets[]
  muzzle .bytes  int32 length + schema id, then a FlatBuffer
  .skel          Spine 3.8 binary
"""
import hashlib
import json
import os
import struct
from pathlib import Path

import lz4.block
import UnityPy
from UnityPy.enums.BundleFile import CompressionFlags
from UnityPy.helpers import CompressionHelper

GAME = Path(os.environ.get("ARKNIGHTS_DATA",
    r"C:\Program Files\Hypergryph Launcher\games\Arknights\Arknights_Data"))
UPDATED, SHIPPED = "PersistentData/Bundles", "StreamingAssets/AB/Windows"


def lz4ak(data, size):
    b = bytearray(data)
    i, n = 0, len(b)
    while i < n:
        literals, match = b[i] & 15, b[i] >> 4
        b[i] = literals << 4 | match
        i += 1
        if literals == 15:
            while b[i] == 255:
                literals += 255
                i += 1
            literals += b[i]
            i += 1
        i += literals
        if i >= n:
            break
        b[i], b[i + 1] = b[i + 1], b[i]
        i += 2
        if match == 15:
            while b[i] == 255:
                i += 1
            i += 1
    return lz4.block.decompress(bytes(b), uncompressed_size=size)


CompressionHelper.DECOMPRESSION_MAP[CompressionFlags.LZHAM] = lz4ak


class Table:
    """One FlatBuffer table; fields are addressed by vtable slot."""

    def __init__(self, data, pos):
        self.data, self.pos = data, pos
        vtable = pos - struct.unpack_from("<i", data, pos)[0]
        size = struct.unpack_from("<H", data, vtable)[0]
        self.slots = struct.unpack_from(f"<{(size - 4) // 2}H", data, vtable + 4)

    @classmethod
    def root(cls, data):
        return cls(data, struct.unpack_from("<I", data)[0])

    def offset(self, slot):
        return self.slots[slot] if slot < len(self.slots) else 0

    def scalar(self, slot, fmt="<i"):
        at = self.offset(slot)
        return struct.unpack_from(fmt, self.data, self.pos + at)[0] if at else 0

    def target(self, slot):
        at = self.offset(slot)
        if not at:
            return None
        at += self.pos
        return at + struct.unpack_from("<I", self.data, at)[0]

    def text(self, slot):
        at = self.target(slot)
        return None if at is None else text_at(self.data, at)

    def table(self, slot):
        return Table(self.data, self.target(slot))

    def items(self, slot):
        """Absolute positions of a vector's 4 byte elements."""
        at = self.target(slot)
        if at is None:
            return []
        return [at + 4 + 4 * i for i in range(struct.unpack_from("<I", self.data, at)[0])]

    def tables(self, slot):
        return [Table(self.data, p + struct.unpack_from("<I", self.data, p)[0]) for p in self.items(slot)]

    def texts(self, slot):
        return [text_at(self.data, p + struct.unpack_from("<I", self.data, p)[0]) for p in self.items(slot)]


def text_at(data, at):
    n = struct.unpack_from("<I", data, at)[0]
    return data[at + 4:at + 4 + n].decode("utf-8")


def sha(data):
    return hashlib.sha256(data).hexdigest()


def cab(path):
    return path.split("/")[-1]


def plain(value):
    """Type tree value in the project's export form: PathIDs are strings, booleans 0/1."""
    if isinstance(value, bool):
        return int(value)
    if value in (float("inf"), float("-inf")):
        return "Infinity" if value > 0 else "-Infinity"   # step keys of animation curves
    if isinstance(value, dict):
        return {k: str(v) if k == "m_PathID" else plain(v) for k, v in value.items()}
    if isinstance(value, (list, tuple)):
        return [plain(v) for v in value]
    if isinstance(value, (bytes, bytearray, memoryview)):
        return bytes(value).hex()
    return value


def references(value):
    if isinstance(value, dict):
        if value.keys() == {"m_FileID", "m_PathID"}:
            yield value["m_FileID"], value["m_PathID"]
        else:
            for v in value.values():
                yield from references(v)
    elif isinstance(value, (list, tuple)):
        for v in value:
            yield from references(v)


class Bundle:
    def __init__(self, name, path):
        raw = path.read_bytes()
        self.name, self.sha256 = name, sha(raw)
        env = UnityPy.load(raw)
        self.asset, = [a for a in env.assets if a.name.startswith("CAB-") and not a.name.endswith(".resS")]
        self.containers = {k: v.path_id for k, v in env.container.items()}
        self.externals = {i + 1: cab(e.path) for i, e in enumerate(self.asset.externals)}

    def tree(self, path_id):
        return self.asset.objects[path_id].read_typetree()

    def text(self, path_id):
        return self.tree(path_id)["m_Script"].encode("utf-8", "surrogateescape")


class Game:
    def __init__(self, root=GAME):
        self.root = Path(root)
        updated = self.root / UPDATED
        self.version = json.loads((updated / "hot_update_list.json").read_bytes())["versionId"]
        manifest = json.loads((updated / "persistent_res_list.json").read_bytes())["manifestName"]
        index = Table.root(self.file(manifest).read_bytes()[128:])
        bundles = index.tables(1)
        self.names = [b.text(0) for b in bundles]
        self.where = {a.text(3).lower(): a.scalar(1) for a in index.tables(2) if a.text(3)}  # raw videos have no path
        self.needs = lambda i: [self.names[struct.unpack_from("<i", index.data, p)[0]] for p in bundles[i].items(3)]
        self.opened = {}
        self._scripts = self._buffs = None

    def file(self, name):
        path = self.root / UPDATED / name
        return path if path.exists() else self.root / SHIPPED / name

    def bundle(self, name):
        if name not in self.opened:
            self.opened[name] = Bundle(name, self.file(name))
        return self.opened[name]

    def holding(self, container):
        return self.bundle(self.names[self.where[container.lower()]])

    @property
    def scripts(self):
        """(CAB, PathID) of a MonoScript -> full class name."""
        if self._scripts is None:
            unit = self.where["dyn/battle/prefabs/characters/char_124_kroos.prefab"]
            shared, = [b for n in self.needs(unit) if n.startswith("anon/")
                       for b in [self.bundle(n)] if any(o.type.name == "MonoScript" for o in b.asset.objects.values())]
            self._scripts = {}
            for pid, o in shared.asset.objects.items():
                if o.type.name == "MonoScript":
                    t = o.read_typetree()
                    space = t["m_Namespace"]
                    self._scripts[shared.asset.name.lower(), pid] = (space + "." if space else "") + t["m_ClassName"]
        return self._scripts

    @property
    def buffs(self):
        """templateKey -> raw BuffTemplate."""
        if self._buffs is None:
            b = self.holding("dyn/config/buff_template_holder.asset")
            holder = plain(b.tree(b.containers["dyn/config/buff_template_holder.asset"]))
            self._buffs = {t["templateKey"]: t for t in holder["_templates"]}
        return self._buffs

    def prefab(self, container, kinds=None):
        """All objects reachable from one prefab inside its own bundle."""
        b = self.holding(container)
        root = b.containers[container]
        trees, queue = {}, [root]
        while queue:
            pid = queue.pop()
            if pid in trees or pid not in b.asset.objects:
                continue
            trees[pid] = b.tree(pid)
            queue += [p for f, p in references(trees[pid]) if f == 0 and p]
        kind = {pid: b.asset.objects[pid].type.name for pid in trees}
        owner = {pid: t["m_Name"] for pid, t in trees.items() if kind[pid] == "GameObject"}
        objects = {}
        for pid in sorted(trees):
            if kinds and kind[pid] not in kinds:
                continue
            t = trees[pid]
            holder = pid if kind[pid] == "GameObject" else t.get("m_GameObject", {}).get("m_PathID")
            item = dict(type=kind[pid], owner=owner.get(holder, ""), fields=plain(t))
            if kind[pid] == "MonoBehaviour":
                script = t["m_Script"]
                item["scriptClass"] = self.scripts[b.externals[script["m_FileID"]].lower(), script["m_PathID"]]
                item["owner"] = item["owner"] or t["m_Name"]
            objects[str(pid)] = item
        return dict(bundle=b.name, sha256=b.sha256, cab=b.asset.name, container=container,
                    pathID=str(root), objects=objects)

    def muzzle(self, unit, skin="DefaultSkin"):
        name = f"dyn/gamedata/bakemuzzledata/character/{unit}_{skin}.bytes".lower()
        if name not in self.where:
            return None
        b = self.holding(name)
        return dict(muzzle(b.text(b.containers[name])), bundle=b.name, sha256=b.sha256)


def muzzle(raw):
    """Baked mount points and events of one skin."""
    n = struct.unpack_from("<i", raw)[0]
    fields, bits = {}, {}

    def floats(table, slot, path):
        at = table.items(slot)
        for i, p in enumerate(at):
            bits[f"{path}/{i}"] = "0x%08x" % struct.unpack_from("<I", table.data, p)[0]
        return [struct.unpack_from("<f", table.data, p)[0] for p in at]

    for face in Table.root(raw[4 + n:]).tables(0):
        side, body = face.text(0), face.table(1)
        base = f"/bakedAnimDatas/{side}"
        mounts, events = {}, {}
        for anim in body.tables(2):
            mounts[anim.text(0)] = {}
            for m in anim.tables(1):
                key, t = str(m.scalar(0)), m.table(1)
                mounts[anim.text(0)][key] = dict(bakedStepInterval=t.scalar(0), frameCount=t.scalar(1),
                    trsData=floats(t, 2, f"{base}/bakedMPDatas/{anim.text(0)}/{key}/trsData"))
        for anim in body.tables(3):
            t = anim.table(1)
            events[anim.text(0)] = dict(eventTime=floats(t, 0, f"{base}/bakedEvents/{anim.text(0)}/eventTime"),
                                        events=t.texts(1))
        fields[side] = dict(md5=body.text(0), skipZeroFrameUpdate=bool(body.scalar(1, "<B")),
                            bakedMPDatas=mounts, bakedEvents=events)
    return dict(fields=dict(bakedAnimDatas=fields), floatBits=bits)
