using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharSkillAffecting : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkTargetHost;
        public bool _checkSpShowedBuff;

        public override SourceType allowedSource
        {
            [Rva(0x12209c0)] get { return SourceType.ALL; }
        }
        [Rva(0x12206d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character; if(c==null)return false;var x=_checkTargetHost?c.FetchHost() as Character:c;bool result=x!=null && x.skill!=null && x.skill.isAffecting;if(_checkSpShowedBuff && x!=null && x.hasSpShowedBuff) result|=!c.isSpShowedBuffCountdown;return result; }
        [Rva(0x1220950)] public CheckCharSkillAffecting() { throw new NoImpl(0x1220950); }
    }
}
