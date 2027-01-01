using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasEnemyIdInCharacterSharedBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x125a7e0)] get { return SourceType.ALL; }
        }
        [Rva(0x125a540)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125a540); }
        [Rva(0x125a780)] public CheckHasEnemyIdInCharacterSharedBlackboard() { throw new NoImpl(0x125a780); }
    }
}
