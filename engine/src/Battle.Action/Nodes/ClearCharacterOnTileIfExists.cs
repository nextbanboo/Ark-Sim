using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearCharacterOnTileIfExists : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x125abf0)] get { return SourceType.ALL; }
        }
        [Rva(0x125aa50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125aa50); }
        [Rva(0x125ab90)] public ClearCharacterOnTileIfExists() { throw new NoImpl(0x125ab90); }
    }
}
