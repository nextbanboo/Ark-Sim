using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasCharacterInRange : ActionNode
    {
        public ActionTargetType _targetType;
        public string _rangeId;
        public bool _checkRadius;
        public float _rangeRadius;
        public bool _globalRange;
        public bool _filterByGroupId;
        public string _filterGroupId;
        public bool _excludeTarget;
        public bool _excludeTrapAndToken;

        public override SourceType allowedSource
        {
            [Rva(0x1211ab0)] get { return SourceType.ALL; }
        }
        [Rva(0x12113e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12113e0); }
        [Rva(0x1211a20)] public CheckHasCharacterInRange() { throw new NoImpl(0x1211a20); }
    }
}
