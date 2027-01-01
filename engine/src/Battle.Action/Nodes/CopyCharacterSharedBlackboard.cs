using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CopyCharacterSharedBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;
        public string _outputKey;
        public bool _copyToSharedBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x1159b00)] get { return SourceType.ALL; }
        }
        [Rva(0x1159890)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1159890); }
        [Rva(0x1159aa0)] public CopyCharacterSharedBlackboard() { throw new NoImpl(0x1159aa0); }
    }
}
