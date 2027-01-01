using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterIsFreelySpawnedFromDeck : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x120a5d0)] get { return SourceType.ALL; }
        }
        [Rva(0x120a400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120a400); }
        [Rva(0x120a560)] public CheckCharacterIsFreelySpawnedFromDeck() { throw new NoImpl(0x120a560); }
    }
}
