using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateTileEffect : ActionNode, IEffectSource
    {
        public string _effectKey;
        public bool _holdIt;
        public bool _verifyBeforeCreate;
        public bool _hasSource;
        public string _tileKeyCol;
        public string _tileKeyRow;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11df080)] get { return SourceType.ALL; }
        }
        [Rva(0x11def10)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11def10); }
        [Rva(0x11debf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11debf0); }
        [Rva(0x11defb0)] public CreateTileEffect() { throw new NoImpl(0x11defb0); }
    }
}
