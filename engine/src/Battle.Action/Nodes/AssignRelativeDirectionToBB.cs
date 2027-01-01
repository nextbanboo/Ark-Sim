using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRelativeDirectionToBB : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e7ba0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e7820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e7820); }
        [Rva(0x10e7b10)] public AssignRelativeDirectionToBB() { throw new NoImpl(0x10e7b10); }
    }
}
