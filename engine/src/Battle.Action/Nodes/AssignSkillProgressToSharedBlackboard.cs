using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSkillProgressToSharedBlackboard : ActionNode
    {
        public ActionTargetType _character;
        public string _progressBBKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e8860)] get { return SourceType.ALL; }
        }
        [Rva(0x10e8600)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_character) as Character;if(c==null || string.IsNullOrEmpty(_progressBBKey) || !c.skill.isAffecting)return false;c.sharedData.blackboard.Assign(_progressBBKey,c.skill.remainingProgress);return true; }
        [Rva(0x10e8800)] public AssignSkillProgressToSharedBlackboard() { throw new NoImpl(0x10e8800); }
    }
}
