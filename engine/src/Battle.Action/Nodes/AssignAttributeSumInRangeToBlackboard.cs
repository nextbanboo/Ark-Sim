using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAttributeSumInRangeToBlackboard : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public string _blackboardKey;
        public TargetOptions _targetOptions;
        public bool _excludeTarget;
        public bool _useGlobalRange;
        public bool _useAttackRange;
        public bool _useTargetRangeInsteadOfSource;
        public bool _useCurrentModeRange;
        public string _rangeId;

        public bool useGlobalRange
        {
            [Rva(0x10f0370)] get { return _useGlobalRange; }
        }
        public bool useAttackRange
        {
            [Rva(0x10f02b0)] get { return _useAttackRange; }
        }
        public bool useTargetRangeInsteadOfSource
        {
            [Rva(0x10f03d0)] get { return _useTargetRangeInsteadOfSource; }
        }
        public bool useCurrentModeRange
        {
            [Rva(0x10f0310)] get { return _useCurrentModeRange; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10f0250)] get { return SourceType.ALL; }
        }
        [Rva(0x10efa30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10efa30); }
        [Rva(0x10f01e0)] public AssignAttributeSumInRangeToBlackboard() { throw new NoImpl(0x10f01e0); }
    }
}
