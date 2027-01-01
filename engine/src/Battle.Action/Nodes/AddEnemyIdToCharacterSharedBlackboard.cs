using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddEnemyIdToCharacterSharedBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x1252d80)] get { return SourceType.ALL; }
        }
        [Rva(0x1252b00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1252b00); }
        [Rva(0x1252d20)] public AddEnemyIdToCharacterSharedBlackboard() { throw new NoImpl(0x1252d20); }
    }
}
