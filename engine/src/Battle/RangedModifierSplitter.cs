using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RangedModifierSplitter : ModifierSplitter
{
    public int damageNodeIndex;
    public IList<Torappu.Battle.Action.ActionNode> m_actions;

    [Rva(0x95c9d0)] public RangedModifierSplitter(Options options) { throw new NoImpl(0x95c9d0); }
    [Rva(0x95c8b0)] public override void Reset(IList<Torappu.Battle.Action.ActionNode> actions, Torappu.Battle.Action.Nodes.ApplyDamage damageNode) { throw new NoImpl(0x95c8b0); }
    [Rva(0x95c830)] public override void OnBeforeApply(KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> pair) { throw new NoImpl(0x95c830); }
    [Rva(0x95c7d0)] public override void OnAfterApply() { throw new NoImpl(0x95c7d0); }
    [Rva(0x95c5d0)] public override KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> CreateModifierPair(ref Modifier modifier) { throw new NoImpl(0x95c5d0); }
    protected RangedModifierSplitter() { } // Placeholder: for subclasses and for loading snapshots
}
