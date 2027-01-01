using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Headb2FinishHighlandAOE : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1272600)] get { return SourceType.ALL; }
        }
        [Rva(0x1272280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;var a=c.attack as AbilityStandard;if(a!=null){var b=a.GetFirstBehaviourOrNull<Headb2AttackHighlandAOE>();if(b!=null)b.StopHeadb2HighlandAOE();}var s=c.skill.ability as AbilityStandard;if(s!=null){var b=s.GetFirstBehaviourOrNull<Headb2S3HighlandAOE>();if(b!=null)b.StopHeadb2HighlandAOE();}return true; }
        [Rva(0x1272590)] public Headb2FinishHighlandAOE() { throw new NoImpl(0x1272590); }
    }
}
