using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HealViaMaxHpRatio : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _healTarget;
        public bool _getMaxHpFromTarget;
        public bool _ignoreHealFree;
        public bool _skipModifierEvent;

        public override SourceType allowedSource
        {
            [Rva(0x11a15e0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11a1640)] get { throw new NoImpl(0x11a1640); }
        }
        [Rva(0x11a1220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var target=GetActionTarget(ref snapshot,_healTarget);if(target==null)return false;var from=target;if(_getMaxHpFromTarget){if(snapshot.source==null)return false;from=snapshot.source;}var hp=from.maxHp;var r=blackboard.GetFpOrDefault("hp_ratio",(FP)0,true);var m=Modifier.NewHeal(r*hp,snapshot.source,target,false);if(_skipModifierEvent)m.SetSharedFlag((Modifier.SharedFlagIndex)7);return target.ApplyModifier(ref m,_ignoreHealFree); }
        [Rva(0x11a1520)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11a1580)] public HealViaMaxHpRatio() { throw new NoImpl(0x11a1580); }
    }
}
