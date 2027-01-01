using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateTileEffectInRange : ActionNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public string _effectKey;
        public bool _holdIt;
        public bool _verifyBeforeCreate;
        public bool _specifyBuildType;
        public BuildableType _buildableType;
        public bool _useAttackRange;

        public override SourceType allowedSource
        {
            [Rva(0x11faff0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fae90)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11fae90); }
        [Rva(0x11fa850)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fa850); }
        [Rva(0x11faf30)] public CreateTileEffectInRange() { throw new NoImpl(0x11faf30); }
    }
}
