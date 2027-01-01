using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SplitDamageToNearbyOperators : ActionNode, IDamageOrHealSourceNode
    {
        public float _splitScale;
        public string _splitScaleKey;
        public string _atkScaleVar;
        public float _defaultAtkScale;
        public bool _skipModifierEvent;
        public bool _ignoreForSp;
        public Modifier.CancelReasonMask _ignoreCancelReasonMask;
        public string _modifierKey;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public TargetOptions _targetOptions;
        public bool _excludeTarget;
        public string _rangeId;
        public bool _checkBuildableType;
        public BuildableType _allowedBuildableType;

        public override SourceType allowedSource
        {
            [Rva(0x117d610)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x117d670)] get { throw new NoImpl(0x117d670); }
        }
        [Rva(0x117cad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117cad0); }
        [Rva(0x117d4e0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x117d540)] public SplitDamageToNearbyOperators() { throw new NoImpl(0x117d540); }
    }
}
