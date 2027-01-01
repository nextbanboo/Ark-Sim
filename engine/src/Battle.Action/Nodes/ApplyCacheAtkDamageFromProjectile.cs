using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyCacheAtkDamageFromProjectile : ApplyDamage
    {
        public bool _transferSource;

        public override SourceType allowedSource
        {
            [Rva(0x1154090)] get { return SourceType.FROM_PROJECTILE; }
        }
        [Rva(0x1153eb0)] public ApplyCacheAtkDamageFromProjectile(DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType, bool useDynamicAttackType, bool transferSource) : base(damageType,applyWay,atkScale,attackType,useDynamicAttackType,string.Empty) { _transferSource=transferSource; }
        [Rva(0x1153c80)] public override Modifier CreateDamageModifier(Entity source, Entity target) { return BattleUtil.CalculateCachedAtkDamageFromProjectile(m_cachedAtk,source,target,_damageType,_applyWay,m_atkScale,_attackType,_transferSource); }
        protected ApplyCacheAtkDamageFromProjectile() { } // Placeholder: for subclasses and for loading snapshots
    }
}
