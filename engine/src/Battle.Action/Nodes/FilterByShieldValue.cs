using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByShieldValue : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public float _shieldValue;
        public string _shieldKey;
        public bool _enableFilterSource;
        public ActionTargetType _filterSource;
        public bool _filterHostOrToken;
        public bool _passIfNoSource;

        public override SourceType allowedSource
        {
            [Rva(0x11fd080)] get { return SourceType.ALL; }
        }
        public bool enableFilterSource
        {
            [Rva(0x11fd0e0)] get { return _enableFilterSource; }
        }
        [Rva(0x11fccc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fccc0); }
        [Rva(0x11fcfe0)] public FilterByShieldValue() { throw new NoImpl(0x11fcfe0); }
    }
}
