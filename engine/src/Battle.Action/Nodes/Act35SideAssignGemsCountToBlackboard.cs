using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideAssignGemsCountToBlackboard : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _excludeLinkGems;
        public string _blackboardKey;
        public string _maxCountKey;
        public int _maxCount;

        public override SourceType allowedSource
        {
            [Rva(0x10b0120)] get { return SourceType.ALL; }
        }
        [Rva(0x10afe50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10afe50); }
        [Rva(0x10b0040)] public Act35SideAssignGemsCountToBlackboard() { throw new NoImpl(0x10b0040); }
    }
}
