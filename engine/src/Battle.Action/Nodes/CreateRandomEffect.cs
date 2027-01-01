using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateRandomEffect : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public string[] _effectKeys;
        public bool _useSourceFaceVector;

        public override SourceType allowedSource
        {
            [Rva(0x115c360)] get { return SourceType.ALL; }
        }
        [Rva(0x115c240)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115c240); }
        [Rva(0x115bea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115bea0); }
        [Rva(0x115c2f0)] public CreateRandomEffect() { throw new NoImpl(0x115c2f0); }
    }
}
