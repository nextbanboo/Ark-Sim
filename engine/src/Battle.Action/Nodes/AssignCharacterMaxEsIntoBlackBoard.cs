using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCharacterMaxEsIntoBlackBoard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e0c10)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10e0a30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e0a30); }
        [Rva(0x10e0bb0)] public AssignCharacterMaxEsIntoBlackBoard() { throw new NoImpl(0x10e0bb0); }
    }
}
