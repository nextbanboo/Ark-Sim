using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterIsMannuallySpawned : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x120a800)] get { return SourceType.ALL; }
        }
        [Rva(0x120a630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120a630); }
        [Rva(0x120a790)] public CheckCharacterIsMannuallySpawned() { throw new NoImpl(0x120a790); }
    }
}
