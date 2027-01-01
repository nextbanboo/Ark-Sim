using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignValueToTraitBB : ActionNode
    {
        public string _blackboardKey;
        public float _value;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e9800)] get { return SourceType.ALL; }
        }
        [Rva(0x10e95e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e95e0); }
        [Rva(0x10e9790)] public AssignValueToTraitBB() { throw new NoImpl(0x10e9790); }
    }
}
