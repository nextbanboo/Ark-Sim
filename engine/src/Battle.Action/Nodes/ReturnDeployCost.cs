using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReturnDeployCost : ActionNode
    {
        public bool _forceToDisplayNumber;
        public bool _forceToDisplayNegativeNumber;
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x127a1c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1279f20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1279f20); }
        [Rva(0x127a130)] public ReturnDeployCost() { throw new NoImpl(0x127a130); }
    }
}
