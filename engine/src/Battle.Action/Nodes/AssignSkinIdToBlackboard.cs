using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSkinIdToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _skinIdBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e8dc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e8b70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var ch=GetActionTarget(ref snapshot,_targetType) as Character;if(ch==null||ch.data?.skinData==null||string.IsNullOrEmpty(ch.data.skinData.skinId))return false;blackboard.Assign(_skinIdBlackboardKey,ch.data.skinData.skinId);return true; }
        [Rva(0x10e8d30)] public AssignSkinIdToBlackboard() { throw new NoImpl(0x10e8d30); }
    }
}
