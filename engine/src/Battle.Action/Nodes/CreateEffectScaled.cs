using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectScaled : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public string _effectKey;
        public float _scaleValue;
        public string _scaleKey;

        public override SourceType allowedSource
        {
            [Rva(0x115b1c0)] get { return SourceType.ALL; }
        }
        [Rva(0x115b060)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115b060); }
        [Rva(0x115ae00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115ae00); }
        [Rva(0x115b100)] public CreateEffectScaled() { throw new NoImpl(0x115b100); }
    }
}
