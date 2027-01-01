using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdvancedApplyHeal : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _sourceType;
        public string _healScaleKey;
        public bool _useDynamicVar;
        public ActionTargetType _targetType;
        public bool _scaleUpIfUnderHpRatio;
        public string _scaleUpByBlackboardKey;
        public string _customModifierKey;
        public bool _useInputTargetAsHealTarget;
        public bool _ignoreHealFree;
        public FP m_cachedAtk;

        public override SourceType allowedSource
        {
            [Rva(0x1197f50)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1197fb0)] get { throw new NoImpl(0x1197fb0); }
        }
        [Rva(0x1197880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1197880); }
        [Rva(0x1197d70)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x1197d70); }
        [Rva(0x1197e60)] public AdvancedApplyHeal() { throw new NoImpl(0x1197e60); }
    }
}
