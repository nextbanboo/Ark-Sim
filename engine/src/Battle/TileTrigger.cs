using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TileTrigger : TargetTrigger
{
    public const int SEARCH_TARGET_TICK = 5;
    public int _minTileNum;
    public TileSelector m_selector;
    public CompoundPeriodicTicker m_findTargetTicker;

    public override Entity target
    {
        [Rva(0xadd370)] get { throw new NoImpl(0xadd370); }
    }
    public Entity owner
    {
        [Rva(0xadd300)] get { throw new NoImpl(0xadd300); }
    }
    [Rva(0xadcfa0)] public override void Reset(Entity owner, Ability ability) { throw new NoImpl(0xadcfa0); }
    [Rva(0xadd0d0)] public override bool Search(bool force) { throw new NoImpl(0xadd0d0); }
    [Rva(0xadce90)] public override bool CheckTargetIn(ILocatable target) { throw new NoImpl(0xadce90); }
    [Rva(0xadce10)] public void Awake() { throw new NoImpl(0xadce10); }
    [Rva(0xadcf30)] public void FixedUpdate() { throw new NoImpl(0xadcf30); }
    [Rva(0xadd200)] public TileTrigger() { throw new NoImpl(0xadd200); }
}
