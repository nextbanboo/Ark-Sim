using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSkillTriggerdCntToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e8b10)] get { return SourceType.ALL; }
        }
        [Rva(0x10e88c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e88c0); }
        [Rva(0x10e8a80)] public AssignSkillTriggerdCntToBlackboard() { throw new NoImpl(0x10e8a80); }
    }
}
