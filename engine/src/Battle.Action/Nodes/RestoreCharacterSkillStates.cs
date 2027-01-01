using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RestoreCharacterSkillStates : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x128b960)] get { return SourceType.ALL; }
        }
        [Rva(0x128b730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null)return false;var h=c.skill.GetBehaviour<SkillProgressHooker>();return h!=null && h.RestoreSkillProgress(); }
        [Rva(0x128b8f0)] public RestoreCharacterSkillStates() { throw new NoImpl(0x128b8f0); }
    }
}
