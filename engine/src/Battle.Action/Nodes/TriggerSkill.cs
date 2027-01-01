using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerSkill : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkBeforeTrigger;

        public override SourceType allowedSource
        {
            [Rva(0x11f0ab0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f0880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null)return false;if(_checkBeforeTrigger){var s=c.skill;if(s==null||!s.IsAvailable((PlayerSide)0)||!s.canCastCheck)return false;}return c.RemoteTrigSkill(); }
        [Rva(0x11f0a40)] public TriggerSkill() { throw new NoImpl(0x11f0a40); }
    }
}
