using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Evade : ActionNode
    {
        public DamageTypeMask _damageMask;
        public SourceApplyWay _applyWayFilter;

        public override SourceType allowedSource
        {
            [Rva(0x1112830)] get { return SourceType.ALL; }
        }
        [Rva(0x11122b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.modifier.isCancelled)return false;var m=snapshot.modifier;if(!_VerifyModifier(ref m)||!BattleController.randomImp.Dice(blackboard.GetFpOrDefault("prob",(FP)0,true))||!m.Cancel(Modifier.CancelReason.MISS))return false;if(snapshot.target!=null)snapshot.target.OnEvadeDamage(ref m);snapshot.modifier=m;return true; }
        [Rva(0x11126a0)] public bool _VerifyModifier(ref Modifier modifier) { return modifier.isDamage&&(_applyWayFilter&modifier.applyWay)==modifier.applyWay&&Misc.IndexBelongToBinaryMask((int)modifier.damageType,(int)_damageMask); }
        [Rva(0x11127c0)] public Evade() { throw new NoImpl(0x11127c0); }
    }
}
