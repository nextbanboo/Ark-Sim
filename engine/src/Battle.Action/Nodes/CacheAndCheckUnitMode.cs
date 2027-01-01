using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CacheAndCheckUnitMode : ActionNode
    {
        public ActionTargetType _targetType;
        public List<int> _currentModes;
        public string _loadCurModeBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x121ebb0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x121e960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121e960); }
        [Rva(0x121eb20)] public CacheAndCheckUnitMode() { throw new NoImpl(0x121eb20); }
    }
}
