using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SplitDamageByMultiAttack : ActionNode, IDamageOrHealSourceNode, IBuffSource, IEffectSource
    {
        public DamageApplyConfig _damageConfig;
        public string _atkScaleKey;
        public float _defaultAtkScale;
        public string _totalCntKey;
        public string _triggeredCntKey;
        public string _finalDamageRatioKey;

        public override SourceType allowedSource
        {
            [Rva(0x117ca10)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x117ca70)] get { throw new NoImpl(0x117ca70); }
        }
        [Rva(0x117c000)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117c000); }
        [Rva(0x117c5f0)] public FP _CalculateHitScale(Blackboard blackboard, FP totalAtkScale, int totalCnt, int triggeredCnt) { throw new NoImpl(0x117c5f0); }
        [Rva(0x117c590)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x117c440)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x117c440); }
        [Rva(0x117c4e0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x117c4e0); }
        [Rva(0x117c7b0)] public SplitDamageByMultiAttack() { throw new NoImpl(0x117c7b0); }
    }
}
