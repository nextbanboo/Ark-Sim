using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AOEElementDamage : ActionNode, IDamageOrHealSourceNode
    {
        public ElementType _elementDamageType;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _isFixedEpDamage;
        public string _fixedEpDamageKey;
        public float _fixedEpDamage;
        public bool _useRadius;
        public string _rangeId;
        public bool _excludeTarget;
        public TargetOptions _targetOptions;
        public TargetOptions m_targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x116a7c0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x116a820)] get { throw new NoImpl(0x116a820); }
        }
        [Rva(0x1169c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1169c80); }
        [Rva(0x116a360)] public ReusableList<Entity> _GetTargets_DISPOSE(Blackboard blackboard, Entity source, Entity target) { throw new NoImpl(0x116a360); }
        [Rva(0x116a110)] public void _DealEpDamage(Entity source, Entity target, FP epDamageRatio, FP fixedEpDamage, Entity mainTarget) { throw new NoImpl(0x116a110); }
        [Rva(0x116a0b0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x116a750)] public AOEElementDamage() { throw new NoImpl(0x116a750); }
    }
}
