using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsTargetsInRangeId : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeIdKey;
        public TargetOptions _targetOptions;
        public bool _useSelectorValidation;
        public ActionTargetType _selectSource;
        public bool _includeBlocked;

        public override SourceType allowedSource
        {
            [Rva(0x120c3a0)] get { return SourceType.ALL; }
        }
        [Rva(0x120b910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120b910); }
        [Rva(0x120c170)] public bool _ValidateTarget(Entity target, Entity selectSource, TargetOptions targetOptions) { throw new NoImpl(0x120c170); }
        [Rva(0x120c300)] public CheckContainsTargetsInRangeId() { throw new NoImpl(0x120c300); }
    }
}
