using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LockCharacterSkillProgress : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1289540)] get { return SourceType.ALL; }
        }
        [Rva(0x12892e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null)return false;var h=c.skill.GetBehaviour<SkillProgressHooker>();if(h==null)return false;h.LockSkillProgress(c.skill.remainingProgress);return true; }
        [Rva(0x12894e0)] public LockCharacterSkillProgress() { throw new NoImpl(0x12894e0); }
    }
}
