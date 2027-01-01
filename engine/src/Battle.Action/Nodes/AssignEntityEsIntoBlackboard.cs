using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEntityEsIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e40c0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10e3f60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e3f60); }
        [Rva(0x10e4060)] public AssignEntityEsIntoBlackboard() { throw new NoImpl(0x10e4060); }
    }
}
