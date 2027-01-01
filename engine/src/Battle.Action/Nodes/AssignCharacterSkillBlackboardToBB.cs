using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCharacterSkillBlackboardToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _sourceBlackboardKey;
        public string _targetBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e1280)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e12e0)] get { throw new NoImpl(0x10e12e0); }
        }
        [Rva(0x10e0fe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e0fe0); }
        [Rva(0x10e1210)] public AssignCharacterSkillBlackboardToBB() { throw new NoImpl(0x10e1210); }
    }
}
