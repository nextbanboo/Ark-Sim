using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectAtScreenPos : ActionNode, IEffectSource
    {
        public string _effectKey;
        public float _screenWidthRatio;
        public float _screenheightRatio;

        public override SourceType allowedSource
        {
            [Rva(0x115a630)] get { return SourceType.ALL; }
        }
        [Rva(0x115a500)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115a500); }
        [Rva(0x115a280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115a280); }
        [Rva(0x115a5a0)] public CreateEffectAtScreenPos() { throw new NoImpl(0x115a5a0); }
    }
}
