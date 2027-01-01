using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptCharacterAttack : ActionNode
    {
        public ActionTargetType _charFrom;
        public bool _resetCD;
        public bool _resetAndClearCD;
        public bool _forceUseCharacterAttack;

        public override SourceType allowedSource
        {
            [Rva(0x11167d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1116510)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1116510); }
        [Rva(0x1116760)] public InterruptCharacterAttack() { throw new NoImpl(0x1116760); }
    }
}
