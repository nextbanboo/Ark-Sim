using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyId : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _filterIds;
        public bool _isUnset;
        public bool _loadIdFromBb;

        public override SourceType allowedSource
        {
            [Rva(0x120ed30)] get { return SourceType.ALL; }
        }
        [Rva(0x120eac0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120eac0); }
        [Rva(0x120ecd0)] public CheckEnemyId() { throw new NoImpl(0x120ecd0); }
    }
}
