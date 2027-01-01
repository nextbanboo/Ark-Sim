using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignHighestBlackboardValueFromBuffs : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _blackboardKey;
        public string _buffKey;
        public bool _getMax;

        public override SourceType allowedSource
        {
            [Rva(0x10e4b20)] get { return SourceType.ALL; }
        }
        [Rva(0x10e4910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e4910); }
        [Rva(0x10e4ac0)] public AssignHighestBlackboardValueFromBuffs() { throw new NoImpl(0x10e4ac0); }
    }
}
