using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterInMagicCircuit : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x119aa40)] get { return SourceType.ALL; }
        }
        [Rva(0x119a810)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119a810); }
        [Rva(0x119a9d0)] public CheckCharacterInMagicCircuit() { throw new NoImpl(0x119a9d0); }
    }
}
