using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class DminonS3Range : PhysicsRange
{
    public bool _includeAnchorItself;
    public HashSet<GridPosition> m_worldTiles;
    public RangeData m_rangeData;
    public List<Collider2D> m_cachedColliders;
    public ObjectPtr<Character> m_owner;
    public bool m_geometryDirty;
    public bool m_dirListenerRegistered;

    public override bool extendable
    {
        [Rva(0xa1c0b0)] get { return false; }
        [Rva(0xa1c300)] set { }
    }
    public Character owner
    {
        [Rva(0xa1c110)] get { throw new NoImpl(0xa1c110); }
    }
    [Rva(0xa1a590)] public bool AddGrid(GridPosition anchor, string rangeId) { throw new NoImpl(0xa1a590); }
    [Rva(0xa1aee0)] public override void OnInit(Options options) { throw new NoImpl(0xa1aee0); }
    [Rva(0xa1b040)] public override void UpdateExtend(FP extend, bool force) { }
    [Rva(0xa1a760)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { throw new NoImpl(0xa1a760); }
    [Rva(0xa1a6e0)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xa1a6e0); }
    [Rva(0xa1a650)] public override bool CheckTargetInOriginRange(ILocatable target) { throw new NoImpl(0xa1a650); }
    [Rva(0xa1a920)] public override List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator) { throw new NoImpl(0xa1a920); }
    [Rva(0xa1b0c0)] public override void UpdateRangeByOptions(Options options) { throw new NoImpl(0xa1b0c0); }
    [Rva(0xa1b160)] public bool _AddPattern(GridPosition anchor, string rangeId) { throw new NoImpl(0xa1b160); }
    [Rva(0xa1b6a0)] public void _OnRangeContentChanged() { throw new NoImpl(0xa1b6a0); }
    [Rva(0xa1b480)] public void _EnsureGeometry() { throw new NoImpl(0xa1b480); }
    [Rva(0xa1bb80)] public void _RebuildColliders(Character o) { throw new NoImpl(0xa1bb80); }
    [Rva(0xa1b770)] public void _RebuildBoxCollider() { throw new NoImpl(0xa1b770); }
    [Rva(0xa1be90)] public static void _SetBoxCollider(BoxCollider2D boxCollider, Vector2 offset, Vector2 size) { throw new NoImpl(0xa1be90); }
    [Rva(0xa1b540)] public void _OnOwnerDirChange(object arg) { throw new NoImpl(0xa1b540); }
    [Rva(0xa1ada0)] public void OnEnable() { throw new NoImpl(0xa1ada0); }
    [Rva(0xa1ac60)] public void OnDisable() { throw new NoImpl(0xa1ac60); }
    [Rva(0xa1aba0)] public void OnDestroy() { throw new NoImpl(0xa1aba0); }
    [Rva(0xa1bf60)] public DminonS3Range() { throw new NoImpl(0xa1bf60); }
}
