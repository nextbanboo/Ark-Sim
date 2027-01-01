using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasEnemyInRange : ActionNode
    {
        public ActionTargetType _soureceType;
        public string _rangeId;
        public bool _useAttackRange;
        public bool _needCheckCount;
        public bool _assignToBB;
        public string _assignBBKey;
        public CompareType _condType;
        public string _countKey;
        public bool _checkRadius;
        public float _rangeRadius;
        public bool _excludeSource;
        public bool _checkId;
        public List<string> _includedBuffIds;
        public List<string> _excludedBuffIds;

        public override SourceType allowedSource
        {
            [Rva(0x1212890)] get { return SourceType.ALL; }
        }
        public bool needCheckCount
        {
            [Rva(0x1212950)] get { return _needCheckCount; }
        }
        public bool assignToBB
        {
            [Rva(0x12128f0)] get { return _assignToBB; }
        }
        [Rva(0x1211b10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1211b10); }
        [Rva(0x12127a0)] public CheckHasEnemyInRange() { throw new NoImpl(0x12127a0); }
    }
}
