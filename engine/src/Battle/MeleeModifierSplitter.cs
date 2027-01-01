using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MeleeModifierSplitter : ModifierSplitter
{
    public Torappu.Battle.Action.Nodes.ApplyModifier m_sharedSplittedNode;

    [Rva(0x950820)] public MeleeModifierSplitter(Options options) : base(options) { m_sharedSplittedNode=new Torappu.Battle.Action.Nodes.ApplyModifier(); }
    [Rva(0x9507d0)] public override void Reset(IList<Torappu.Battle.Action.ActionNode> actions, Torappu.Battle.Action.Nodes.ApplyDamage damageNode) { base.Reset(actions,damageNode);Torappu.Battle.Action.ActionUtil.ReplaceFirst(actions,damageNode,m_sharedSplittedNode); }
    [Rva(0x527f60)] public override void OnBeforeApply(KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> pair) { }
    [Rva(0x527f60)] public override void OnAfterApply() { }
    [Rva(0x950690)] public override KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> CreateModifierPair(ref Modifier modifier) { return new KeyValuePair<Modifier,Torappu.Battle.Action.Nodes.ApplyModifier>(modifier,m_sharedSplittedNode); }
    protected MeleeModifierSplitter() { } // Placeholder: for subclasses and for loading snapshots
}
