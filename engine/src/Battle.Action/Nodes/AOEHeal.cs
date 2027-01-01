using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AOEHeal : ActionNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public TargetOptions _targetOptions;
        public bool _excludeTarget;
        public string _rangeId;
        public bool _useAttackRange;
        public bool _ignoreHealFree;
        public bool _createEffect;
        public string _healEffectKey;
        public string _healScale;
        public SideType _sourceSideType;
        public FP m_cachedAtk;

        public override SourceType allowedSource
        {
            [Rva(0x1197560)] get { return SourceType.ALL; }
        }
        [Rva(0x1196b50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1196b50); }
        [Rva(0x1197410)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1197410); }
        [Rva(0x11974c0)] public AOEHeal() { throw new NoImpl(0x11974c0); }
    }
}
