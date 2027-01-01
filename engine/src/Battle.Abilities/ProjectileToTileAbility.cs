using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProjectileToTileAbility : CastOnTileAbility
{
    public string _projectileKey;
    public Entity.MountPointType _mountPointType;
    public DamageType _damageType;
    public float _atkScale;
    public string _atkScaleKey;
    public ElementType _elementDamageType;
    public float _epDamageRatio;
    public bool _useCachedAtkOnly;
    public bool _transferSource;
    public bool _finishProjectileWhenCastStart;
    public bool _notClearProjectileOnCastStart;
    public bool _waitForProjectileInvalid;
    public bool _fireAttackFinishWhenProjectileInvalid;
    public float _minPostDelayWhenProjectileInvalid;
    public Modifier.SourceAttackType _attackType;
    public List<ObjectPtr<Projectile>> m_projectiles;
    public FP m_epDamageRatio;
    public FP m_atkScale;
    public List<Torappu.Battle.Action.ActionNode> m_actions;

    public bool waitForProjectileInvalid
    {
        [Rva(0xfab5f0)] get { return _waitForProjectileInvalid; }
    }
    public bool hasEpDamage
    {
        [Rva(0xfab470)] get { return _elementDamageType != ElementType.NONE; }
    }
    public bool useCachedAtkOnly
    {
        [Rva(0xfab590)] get { return _useCachedAtkOnly; }
    }
    public override SourceApplyWay applyWay
    {
        [Rva(0xfab350)] get { return SourceApplyWay.RANGED; }
    }
    public override Modifier.SourceAttackType attackType
    {
        [Rva(0xfab410)] get { return _attackType; }
    }
    public FP atkScale
    {
        [Rva(0xfab3b0)] get { return m_atkScale; }
    }
    public List<ObjectPtr<Projectile>> projectiles
    {
        [Rva(0xfab530)] get { return m_projectiles; }
    }
    public Entity.MountPointType mountPointType
    {
        [Rva(0xfab4d0)] get { return _mountPointType; }
    }
    [Rva(0xfaa330)] public override void DoSetData(Entity owner, Options options) {
        base.DoSetData(owner, options);
        m_atkScale = (FP)_atkScale;
        m_epDamageRatio = (FP)_epDamageRatio;
        if (blackboard != null)
        {
            m_atkScale = BattleUtil.MergeScale(m_atkScale, (FP)blackboard.GetFloatOrDefault(_atkScaleKey, 1f, false));
            m_epDamageRatio = (FP)blackboard.GetFloatOrDefault("ep_damage_ratio", _epDamageRatio, false);
            m_epDamageRatio = TSMath.Max(m_epDamageRatio, (FP)0);
        }
        m_actions.Clear();
        m_actions.Add(CreateDamageNode(_damageType, m_atkScale));
        if (_elementDamageType == ElementType.NONE) return;
        m_actions.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());
        m_actions.Add(CreateElementDamageNode(_elementDamageType, m_epDamageRatio));
    }
    [Rva(0xfaa8c0)] public override Torappu.Battle.Action.Nodes.ApplyDamage NewDamageNode(DamageType damageType, FP atkScale) {
        if (_useCachedAtkOnly)
            return new Torappu.Battle.Action.Nodes.ApplyCacheAtkDamageFromProjectile(damageType, applyWay, atkScale, attackType, useDynamicAttackType, _transferSource);
        return new Torappu.Battle.Action.Nodes.ApplyDamage(damageType, applyWay, atkScale, attackType, useDynamicAttackType, string.Empty);
    }
    [Rva(0xfaa7f0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if((int)ev!=0)return null;PreprocessActionsForProjectile(m_actions);return m_actions; }
    [Rva(0xfa9aa0)] public void ApplyAtkScale(FP atkScale, bool overwrite, bool createNewNode, bool mergeDamgeNodeAtkScale) { throw new NoImpl(0xfa9aa0); }
    [Rva(0xfa9be0)] public void ApplyElementDamageScale(FP epDamageScale, bool createNewNode) { throw new NoImpl(0xfa9be0); }
    [Rva(0xfa9d70)] public void CreateAndReplaceDamageNode(float atkScale, IList<Torappu.Battle.Action.ActionNode> actionNodes) { throw new NoImpl(0xfa9d70); }
    [Rva(0xfaa6c0)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xfaa6c0); }
    [Rva(0xfaaf80)] public override void Reset()
    {
        base.Reset();
        m_projectiles.Clear();
    }
    [Rva(0xfaa780)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfaad00)] public override void OnCastStart() {
        base.OnCastStart();
        if (_finishProjectileWhenCastStart && m_projectiles.Count > 0)
        {
            for (int i = 0; i < m_projectiles.Count; i++)
                if (m_projectiles[i].isValid) m_projectiles[i].Lock().Interrupt();
        }
        if (!_notClearProjectileOnCastStart) m_projectiles.Clear();
    }
    [Rva(0xfaac20)] public override void OnCastOnTile(Tile tile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { base.OnCastOnTile(tile,actions,buffs,attachments);CreateProjectileOnTile(tile); }
    [Rva(0xfaa0b0)] public virtual void CreateProjectileOnTile(Tile tile) {
        m_projectiles.Add(BattleController.instance.CreateProjectile(GetProjectileKey(), owner, owner.GetMountPoint(_mountPointType), tile, this, out var graphic));
        if (graphic != null) m_projectiles.Add(graphic);
    }
    [Rva(0xfaaed0)] public override IEnumerator OnWaitForPostDelay() { return new _OnWaitForPostDelay_d__47(0){__4__this=this}; }
    [Rva(0xfaaa50)] public override void OnCastEnd(FinishReason reason) {
        base.OnCastEnd(reason);
        if (!_waitForProjectileInvalid) return;
        for (int i = 0; i < m_projectiles.Count; i++)
            if (m_projectiles[i].isValid) m_projectiles[i].Lock().Interrupt();
        m_projectiles.Clear();
    }
    [Rva(0xfa9d10)] public override bool CheckIsDamageOrHealSource() { return true; }
    [Rva(0xfab020)] public bool _CheckProjectileValid() { for (int i = 0; i < m_projectiles.Count; i++) if (m_projectiles[i].isValid && (int)m_projectiles[i].Lock().type != 2) return true; return false; }
    [Rva(0xfa8920)] public virtual string GetProjectileKey() { return _projectileKey; }
    [Rva(0xfab1a0)] public ProjectileToTileAbility() { throw new NoImpl(0xfab1a0); }
    [Rva(0xf87500)] public IEnumerator __n__0() { throw new NoImpl(0xf87500); }

    public sealed partial class _OnWaitForPostDelay_d__47 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ProjectileToTileAbility __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPostDelay_d__47(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xfb5720)] public bool MoveNext() {
        var ability = __4__this;
        switch (__1__state)
        {
            case 0:
                __1__state = -1;
                if (!ability._waitForProjectileInvalid)
                {
                    __2__current = new EasyToStartAbility._OnWaitForPostDelay_d__21(0) { __4__this = ability };
                    __1__state = 1;
                }
                else
                {
                    __2__current = AsyncUtil.WaitWhileForFixedSeconds(new Func<bool>(ability._CheckProjectileValid), Consts.LARGE_TIME);
                    __1__state = 2;
                }
                return true;
            case 1:
            case 3:
                __1__state = -1;
                return false;
            case 2:
                __1__state = -1;
                ability.m_projectiles.Clear();
                if (ability._fireAttackFinishWhenProjectileInvalid)
                    ability.owner.eventPool.Emit(Entity.Event.ON_ATTACK_FINISHED_EVENT, ability);
                var delay = TSMath.Max((FP)ability._minPostDelayWhenProjectileInvalid,
                    ability.m_cachedDuration - (BattleController.fixedPlayTime - ability.m_realStartTime));
                if (!MathUtil.GT(delay, (FP)0)) return false;
                __2__current = AsyncUtil.WaitForFixedSeconds(delay);
                __1__state = 3;
                return true;
            default:
                return false;
        }
    }
        [Rva(0xfb5a80)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPostDelay_d__47() { } // Placeholder: for subclasses and for loading snapshots
    }
}
