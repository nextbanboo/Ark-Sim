using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RangedAttack : AbstractBasicAttack, IOnPrefabUpdated
{
    public string _projectileKey;
    public Entity.MountPointType _mountPointType;
    public bool _useMountGroup;
    public Entity.MountPointGroup _mountGroup;
    public DamageType _damageType;
    public bool _waitForProjectileInvalid;
    public bool _notClearProjectileWhenCastEnd;
    public bool _fireAttackFinishWhenProjectileInvalid;
    public float _minPostDelayWhenProjectileInvalid;
    public bool _waitForAnimEndWhenProjectileInvalid;
    public ProjectileDestinationType _projectileDestination;
    public DamageType _extraDamageType;
    public bool _emitToInputPosWhenTargetIsInvalid;
    public bool _emitToInputRootTileWhenTargetIsInvalid;
    public bool _useCachedAtkOnly;
    public bool _transferSource;
    public string[] _extraProjectileKeys;
    public bool _fireCreateProjectileEvent;
    public List<ObjectPtr<Projectile>> m_projectiles;
    public List<Entity.MountPointType> m_mountPointsCache;
    public int m_mountPointIndex;

    public virtual bool waitForProjectileInvalid
    {
        [Rva(0xf96f10)] get { return _waitForProjectileInvalid; }
    }
    public virtual bool emitToInputPosWhenTargetIsInvalid
    {
        [Rva(0xf9b170)] get { return _emitToInputPosWhenTargetIsInvalid; }
    }
    public override SourceApplyWay applyWay
    {
        [Rva(0xf9b0b0)] get { return SourceApplyWay.RANGED; }
    }
    public override DamageType damageType
    {
        [Rva(0xf9b110)] get { return _damageType; }
    }
    public override DamageType extraDamageType
    {
        [Rva(0xf9b1d0)] get { return _extraDamageType; }
    }
    public bool useCachedAtkOnly
    {
        [Rva(0xf9b2f0)] get { return _useCachedAtkOnly; }
    }
    public string projectileKey
    {
        [Rva(0xf9b290)] get { return _projectileKey; }
    }
    public bool useMountGroup
    {
        [Rva(0xf9b350)] get { return _useMountGroup; }
    }
    public List<Entity.MountPointType> mountPointCache
    {
        [Rva(0xf9b230)] get { return m_mountPointsCache; }
    }
    [Rva(0xf9a730)] public override void OnCastStart() { base.OnCastStart(); m_projectiles.Clear(); }
    [Rva(0xf9ac00)] public override bool UpdateTargets(bool updateInputPos) { bool result = base.UpdateTargets(updateInputPos); RebuildMountPointCacheIfNeeded(); return result; }
    [Rva(0xf9a8e0)] public void RebuildMountPointCacheIfNeeded() { if(!_useMountGroup) return; m_mountPointsCache??=new List<Entity.MountPointType>();m_mountPointsCache.Clear();m_mountPointIndex=0;for(int i=0;i<(castTargets?.Count??0);i++) m_mountPointsCache.Add(_mountGroup.GetNextMountPoint()); }
    [Rva(0xf99460)] public override bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(base.DoCastOnTargets(actions,buffs,attachments)) return true; if(!allowNoTarget) return false; FixedPosition loc; if(_emitToInputRootTileWhenTargetIsInvalid) loc=new FixedPosition(GridPosition.FromVectorPosition(m_inputTarget.Key).asLocalPosition); else {if(!emitToInputPosWhenTargetIsInvalid) return false; loc=new FixedPosition(m_inputTarget.Key);} m_projectiles.Add(CreateProjectile(loc,out var fake)); if(fake!=null) m_projectiles.Add(fake); return false; }
    [Rva(0xf9a1a0)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { base.OnCastOnTarget(target,actions,null,null); ILocatable loc; switch(_projectileDestination){case ProjectileDestinationType.INPUT_POINT:loc=new FixedPosition(m_inputTarget.Key);break;case ProjectileDestinationType.INPUT_VECTOR3:loc=new FixedPosition(target.mapPositionV3);break;case ProjectileDestinationType.TARGET_ROOT_TILE:loc=new FixedPosition(target.rootTile);break;case ProjectileDestinationType.INPUT_VEC3_WITH_TILE_HEIGHT:var v=target.mapPositionV3;v.z=target.rootTile.mapPositionV3.z;loc=new FixedPosition(v);break;default:loc=target.hitMountPoint;break;} m_projectiles.Add(CreateProjectile(loc,out var fake));if(fake!=null)m_projectiles.Add(fake); }
    [Rva(0xf99b20)] public ILocatable GetTargetLocatable(Entity target) { throw new NoImpl(0xf99b20); }
    [Rva(0xf999d0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf99a40)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if (ev != Projectile.Event.ON_HIT_OBJECT) return null; PreprocessActionsForProjectile(m_actions); return m_actions; }
    [Rva(0xf99870)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xf99870); }
    [Rva(0xf9ab10)] public override void Reset() { base.Reset(); m_projectiles.Clear(); _ClearMountPointsCache(); }
    [Rva(0xf9ae10)] public void _ClearMountPointsCache() { if (m_mountPointsCache == null) return; m_mountPointIndex = 0; m_mountPointsCache.Clear(); }
    [Rva(0xf9a830)] public override IEnumerator OnWaitForPostDelay() { return new _OnWaitForPostDelay_d__51(0){__4__this=this}; }
    [Rva(0xf9a0e0)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason); if (_waitForProjectileInvalid && !_notClearProjectileWhenCastEnd) ClearProjectile(); _ClearMountPointsCache(); }
    [Rva(0xf99010)] public override void ClearProjectile() { for(int i=0;i<m_projectiles.Count;i++) if(m_projectiles[i].isValid) m_projectiles[i].Lock().Interrupt(); m_projectiles.Clear(); }
    [Rva(0xf99db0)] public override Torappu.Battle.Action.Nodes.ApplyDamage NewDamageNode(DamageType damageType, FP atkScale) { if (_useCachedAtkOnly) return new Torappu.Battle.Action.Nodes.ApplyCacheAtkDamageFromProjectile(damageType, applyWay, atkScale, attackType, useDynamicAttackType, _transferSource); return new Torappu.Battle.Action.Nodes.ApplyDamage(damageType,applyWay,atkScale,attackType,useDynamicAttackType,string.Empty); }
    [Rva(0xf991b0)] public virtual Projectile CreateProjectile(ILocatable target, out Projectile fakeProjectile) { var controller=BattleController.instance; var key=GetProjectileKey(); var source=owner; MountPoint start; if(!_useMountGroup || (m_mountPointsCache?.Count ?? 0)<=m_mountPointIndex) start=owner.GetMountPoint(_mountPointType); else {int i=m_mountPointIndex++; start=owner.GetMountPoint(m_mountPointsCache[i]);} var projectile=controller.CreateProjectile(key,source,start,target,this,out fakeProjectile); if(_fireCreateProjectileEvent) owner.eventPool.Emit(Entity.Event.ON_CREATE_PROJECTILE,projectile); return projectile; }
    [Rva(0xf9aea0)] public MountPoint _GetMountPoint() { throw new NoImpl(0xf9aea0); }
    [Rva(0xf93e10)] public virtual string GetProjectileKey() { return _projectileKey; }
    [Rva(0xf9ac90)] public bool _CheckProjectileValid() { for(int i=0;i<m_projectiles.Count;i++) if(m_projectiles[i].isValid && m_projectiles[i].Lock().type!=Projectile.Type.ONLY_GRAPHIC) return true; return false; }
    [Rva(0xf98f00)] public virtual void CheckProjectileNameOnApplied(string projectileKey) { throw new NoImpl(0xf98f00); }
    [Rva(0xf9a7d0)] public void OnPrefabUpdated() { }
    [Rva(0xf99f40)] public override void OnAttackTimeChanged(FP newValue) { base.OnAttackTimeChanged(newValue); for(int i=0;i<m_projectiles.Count;i++) if(m_projectiles[i].isValid) m_projectiles[i].Lock().OnAttackTimeChanged(newValue); }
    [Rva(0xf9afe0)] public RangedAttack() { throw new NoImpl(0xf9afe0); }
    [Rva(0xf87500)] public IEnumerator __n__0() { throw new NoImpl(0xf87500); }

    public enum ProjectileDestinationType
    {
        TARGET = 0,
        INPUT_POINT = 1,
        INPUT_VECTOR3 = 2,
        TARGET_ROOT_TILE = 3,
        INPUT_VEC3_WITH_TILE_HEIGHT = 4,
    }

    public sealed partial class _OnWaitForPostDelay_d__51 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public RangedAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPostDelay_d__51(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf9ca80)] public bool MoveNext() { var a=__4__this; switch(__1__state){case 0:__1__state=-1;if(!a.waitForProjectileInvalid){__2__current=new EasyToStartAbility._OnWaitForPostDelay_d__21(0){__4__this=a};__1__state=1;}else{__2__current=AsyncUtil.WaitWhileForFixedSeconds(a._CheckProjectileValid,Consts.LARGE_TIME);__1__state=2;}return true;case 2:__1__state=-1;a.m_projectiles.Clear();if(a._fireAttackFinishWhenProjectileInvalid)a.owner.eventPool.Emit(Entity.Event.ON_ATTACK_FINISHED_EVENT,a);FP remaining=a.m_cachedDuration-(BattleController.fixedPlayTime-a.m_realStartTime);if(a._waitForAnimEndWhenProjectileInvalid){__2__current=a.WaitForNextEvent(Entity.Event.ON_ABILITY_ANIM_END_EVENT,TSMath.Max(remaining,(FP)a._minPostDelayWhenProjectileInvalid));__1__state=3;return true;}if(MathUtil.GT(remaining,(FP)0)){__2__current=AsyncUtil.WaitForFixedSeconds(remaining);__1__state=4;return true;}return false;case 1:case 3:case 4:__1__state=-1;return false;default:return false;} }
        [Rva(0xf9ce50)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPostDelay_d__51() { } // Placeholder: for subclasses and for loading snapshots
    }
}
