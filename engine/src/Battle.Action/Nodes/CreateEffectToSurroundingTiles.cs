using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectToSurroundingTiles : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public string _effectKey;

        public override SourceType allowedSource
        {
            [Rva(0x115b7e0)] get { return SourceType.ALL; }
        }
        [Rva(0x115b6b0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115b6b0); }
        [Rva(0x115b220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115b220); }
        [Rva(0x115b750)] public CreateEffectToSurroundingTiles() { throw new NoImpl(0x115b750); }
    }
}
