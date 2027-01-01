using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SplashDamage : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _excludeTargetType;
        public DamageType _damageType;
        public SourceApplyWay _sourceApplyWay;
        public bool _excludeTarget;
        public string _damageScale;
        public bool _createEffect;
        public Modifier.SourceAttackType _attackType;
        public static FP LOCK;
        public static FP UNLOCK;

        public override SourceType allowedSource
        {
            [Rva(0x117bf90)] get { return SourceType.ALL; }
        }
        [Rva(0x117b4e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        blackboard.Assign("avoid_dup_trigger_lock", LOCK);
        var source = GetActionTarget(ref snapshot, _sourceType);
        if (source == null) return false;
        var scale = blackboard.GetFpOrDefault(_damageScale, (FP)1f, true);
        var effect = blackboard.GetStringOrDefault("effect", string.Empty, true);
        var attack = (source as Unit)?.GetCurrentAttackOrCombatAbility();
        if (attack != null && attack.selector != null)
        {
            scale = BattleUtil.MergeScale(scale, attack.atkScale);
            IExcludeTarget filter = null;
            if (_excludeTarget)
            {
                filter = attack.selector as IExcludeTarget;
                if (filter == null) { DLog.LogError("selector won't exclude target"); return false; }
                var excluded = GetActionTarget(ref snapshot, _excludeTargetType);
                if (excluded != null) filter.AddExcludeTarget(excluded);
            }
            using (var targets = attack.selector.FindTargets_DISPOSE(source))
            {
                int count = targets?.Count ?? 0;
                for (int i = 0; i < count; i++) _DealDamage(source, targets[i], scale, effect);
            }
            if (_excludeTarget) filter.ClearExcludeTarget();
        }
        blackboard.Assign("avoid_dup_trigger_lock", UNLOCK);
        return true;
    }
        [Rva(0x117bc50)] public void _DealDamage(Entity source, Entity target, FP damageScale, string effectKey) { var mod=BattleUtil.CalculateDamageBySource(source,target,_damageType,_sourceApplyWay,damageScale,_attackType);target.ApplyModifier(ref mod,false);if(_createEffect)BattleController.instance.CreateEffect(effectKey,target,source,1f); }
        [Rva(0x117bf00)] public SplashDamage() { throw new NoImpl(0x117bf00); }
        static SplashDamage() { } // .cctor 0x117be70: static data is imported from original memory
    }
}
