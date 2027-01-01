using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCameraEffect : ActionNode, IEffectSource
    {
        public string _effectKey;
        public bool _collectedToController;

        public override SourceType allowedSource
        {
            [Rva(0x115a220)] get { return SourceType.ALL; }
        }
        [Rva(0x115a0f0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115a0f0); }
        [Rva(0x1159fb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1159fb0); }
        [Rva(0x115a190)] public CreateCameraEffect() { throw new NoImpl(0x115a190); }
    }
}
