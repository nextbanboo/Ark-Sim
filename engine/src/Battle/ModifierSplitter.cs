using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class ModifierSplitter
{
    public Torappu.Battle.Action.Nodes.ApplyDamage m_damageNode;
    public ListDict<ObjectPtr<Entity>, KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier>> m_cachedSplittedModifiers;

    public Options options { get; set; }
    [Rva(0x950f10)] public ModifierSplitter(Options options) { m_cachedSplittedModifiers=new ListDict<ObjectPtr<Entity>,KeyValuePair<Modifier,Torappu.Battle.Action.Nodes.ApplyModifier>>();this.options=options; }
    [Rva(0x950f00)] public virtual void Reset(IList<Torappu.Battle.Action.ActionNode> actions, Torappu.Battle.Action.Nodes.ApplyDamage damageNode) { m_damageNode = damageNode; }
    [Rva(0x950ea0)] public void OnStart() { m_cachedSplittedModifiers.Clear(); }
    [Rva(0x9508e0)] public virtual void BeforeApply(Entity source, Entity target, bool firstTouch, Entity mainTarget) { if(!m_cachedSplittedModifiers.TryGetValue(target,out var pair)){if(source==null)return;var m=m_damageNode.CreateDamageModifierWithMainTarget(source,target,mainTarget).Split(options.splitTimes);pair=CreateModifierPair(ref m);m_cachedSplittedModifiers[target]=pair;}var mod=pair.Key;if(!firstTouch)mod.ignoreForSp=true;pair.Value.modifier=mod;OnBeforeApply(pair); }
    [Rva(0x9508a0)] public virtual void AfterApply(Entity source, Entity target) { OnAfterApply(); }
    public abstract void OnBeforeApply(KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> pair);
    public abstract void OnAfterApply();
    public abstract KeyValuePair<Modifier, Torappu.Battle.Action.Nodes.ApplyModifier> CreateModifierPair(ref Modifier modifier);
    protected ModifierSplitter() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Options
    {
        public int splitTimes;

    }
}
