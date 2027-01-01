using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffWithOverrideEffect : ActionNode, IBuffSource, IEffectSource, ICreateBuffNode
    {
        public string _effectKey;
        public BuffData _buff;
        public ActionTargetType _buffOwner;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _hookEffectBySkinId;
        public string _skinIdBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10fde50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fdcb0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10fdcb0); }
        [Rva(0x10fd930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_buffOwner);if(x==null)return false;var k=_effectKey;if(string.IsNullOrEmpty(k))k=blackboard.GetStringOrDefault("effect",string.Empty,false);if(_hookEffectBySkinId&&!string.IsNullOrEmpty(k)){var skin=blackboard.GetStringOrDefault(_skinIdBlackboardKey,string.Empty,false);if(BattleController.instance.skinHookerDataController.TryHookEffect(skin,k,out var newKey))k=newKey;}_buff.overrideEffectKey=k;var bb=new Blackboard(blackboard);var b=x.AddBuff(_buff,snapshot.buff.source,snapshot.buff.ability,bb,null,null,null);if(_isDerivedBuff)Buff.AddDerivedBuffSafe(snapshot.buff,b,_finishDerivedBuffIfParentFinish);return true; }
        [Rva(0x10fdc20)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10fdc20); }
        [Rva(0x10fdd50)] public CreateBuffWithOverrideEffect() { throw new NoImpl(0x10fdd50); }
    }
}
