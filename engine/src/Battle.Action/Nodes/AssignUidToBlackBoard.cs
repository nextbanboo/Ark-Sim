using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignUidToBlackBoard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public string _blackBoardKey;
        public bool _assignAsInt;

        public override SourceType allowedSource
        {
            [Rva(0x10e8fd0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e8e20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e8e20); }
        [Rva(0x10e8f70)] public AssignUidToBlackBoard() { throw new NoImpl(0x10e8f70); }
    }
}
