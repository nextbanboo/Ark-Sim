using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignUidToBuffBlackBoard : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _buffKey;
        public string _blackBoardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e9250)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e92b0)] get { throw new NoImpl(0x10e92b0); }
        }
        [Rva(0x10e9030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e9030); }
        [Rva(0x10e91e0)] public AssignUidToBuffBlackBoard() { throw new NoImpl(0x10e91e0); }
    }
}
