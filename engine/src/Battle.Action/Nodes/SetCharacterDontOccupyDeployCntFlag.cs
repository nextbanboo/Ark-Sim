using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCharacterDontOccupyDeployCntFlag : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x127ae20)] get { return SourceType.ALL; }
        }
        [Rva(0x127ac60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127ac60); }
        [Rva(0x127adc0)] public SetCharacterDontOccupyDeployCntFlag() { throw new NoImpl(0x127adc0); }
    }
}
