using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _useSpecialBuffSource;
        public ActionTargetType _specialBuffSource;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _inherateSourceProjectileFromParentBuff;
        public bool _hookEffectKeyFromSourceProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x10f4950)] get { return SourceType.FROM_BUFF; }
        }
        public virtual BuffData data
        {
            [Rva(0x10fd7e0)] get { return _buff; }
        }
        [Rva(0x10fdeb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_buffOwner);if(x==null)return false;Entity s=null;Ability a=null;if(snapshot.buff!=null){s=snapshot.buff.source;a=snapshot.buff.ability;}if(_useSpecialBuffSource)s=GetActionTarget(ref snapshot,_specialBuffSource);string key=null;if(_hookEffectKeyFromSourceProjectile){var k=data.overrideEffectKey;key=k;if(snapshot.buff!=null){var p=snapshot.buff.sourceProjectile;if(p!=null && p.effectReplacePairs!=null){foreach(var pair in p.effectReplacePairs){if(string.Equals(pair.fromEffect,k)){key=pair.toEffect;break;}}}}}var bb=new Blackboard(blackboard);var b=x.AddBuff(data,s,a,bb,null,_inherateSourceProjectileFromParentBuff?snapshot.buff.sourceProjectile:null,key);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);return true; }
        [Rva(0x10fe270)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fe270); }
        [Rva(0x10fe300)] public string TryHookEffect(ref Context.Snapshot snapshot, string originalEffect) { throw new NoImpl(0x10fe300); }
        [Rva(0x10fe450)] public CreateBuff() { throw new NoImpl(0x10fe450); }
    }
}
