using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class NetCatcherProjectile : LinkProjectile
{
    public string _blackboardPrefix;
    public int _pullForceLevel;
    public float _firstPartTime;
    public bool _stopAfterFirstPulledBack;
    public bool _allowInputTargetDead;
    public float _secondPullSourceOffset;
    public float _secondPartTime;
    public bool _stopAfterSecondPulledBack;
    public float _maxRandomOffset;
    public int m_pullForceLevel;
    public Vector2 m_firstPullBackDestination;
    public Vector2 m_secondPullBackDestination;
    public Vector2 m_lastInputTargetMapPosition;
    public bool m_isFirstPart;
    public bool m_isPullStopped;
    public const int FILTER_TOO_HEAVY_MASS_LEVEL = 3;

    public Vector2 firstPullBackDestination
    {
        [Rva(0x95b390)] get { return m_firstPullBackDestination; }
    }
    public bool isFirstPart
    {
        [Rva(0x95b400)] get { return m_isFirstPart; }
    }
    public int pullForceLevel
    {
        [Rva(0x95b460)] get { return m_pullForceLevel; }
    }
    [Rva(0x95a990)] public override void OnReset() { base.OnReset();m_isPullStopped=false; }
    [Rva(0x95a090)] public override void OnInit(float initHeight) {
        base.OnInit(initHeight);
        var standard = ability as AbilityStandard;
        if (standard == null)
        {
            DLog.LogError("NetCatcherProjectile need a Ability");
            return;
        }
        if (!_allowInputTargetDead)
        {
            if (standard.inputTarget.Value.Lock() == null)
            {
                DLog.LogError("NetCatcherProjectile need a |inputTarget| from Ability");
                return;
            }
        }
        else
        {
            m_lastInputTargetMapPosition = standard.inputTarget.Key;
            if (standard.inputTarget.Value.isValid)
                m_lastInputTargetMapPosition = standard.inputTarget.Value.Lock().mapPosition;
        }
        m_firstPullBackDestination = standard.inputTarget.Key;
        m_pullForceLevel = _pullForceLevel;
        if (blackboard != null)
        {
            var board = string.IsNullOrEmpty(_blackboardPrefix) ? blackboard : blackboard.GenerateBlackboardWithPrefix(_blackboardPrefix);
            if (board != null)
                m_pullForceLevel = board.GetIntOrDefault("force", m_pullForceLevel, false);
        }
        if (type != Type.ONLY_GRAPHIC)
        {
            var origin = m_source.Lock();
            if (origin != null)
            {
                var pos = origin.mapPosition;
                var direction = SharedConsts.FOUR_WAYS[(int)origin.direction];
                float offset = BattleController.randomImp.Range(0f, _maxRandomOffset) + _secondPullSourceOffset;
                m_secondPullBackDestination = direction * offset + pos;
            }
            else
                m_secondPullBackDestination = m_firstPullBackDestination;
        }
        m_isFirstPart = true;
    }
    [Rva(0x95a7c0)] public override void OnProjectileStop() { base.OnProjectileStop();if(m_isAttachedToTarget && BattleUtil.ValidAndAlive(m_linkTarget)){m_isAttachedToTarget=false;var t=m_linkTarget.Lock() as Enemy;if(t!=null){t.EndPull(this);m_isPullStopped=true;var c=source as Character;if(c!=null)c.SearchBlockeeImmediate();}}BattleController.StopAllBattleCoroutines(this,true); }
    [Rva(0x95ad60)] public void SetPullForceLevel(int level) { m_pullForceLevel = level; }
    [Rva(0x9599a0)] public override bool ExtraCheckToFinish() { if(!m_isFirstPart)return true;var t=m_linkTarget.Lock() as Enemy;if(t!=null)t.TryEarlyStopPull(this);m_isFirstPart=false;m_isPullStopped=false;BattleController.StartBattleCoroutine(this,DoLink_SecondPart(m_linkTarget.Lock()));return false; }
    [Rva(0x95b1f0)] public void _StopForceOnEnemy(Entity rawTarget) { if(rawTarget is Enemy e&&e!=null)e.TryEarlyStopPull(this); }
    [Rva(0x95aee0)] public void StartSecondPartProjectile() { m_isFirstPart=false;m_isPullStopped=false;BattleController.StartBattleCoroutine(this,DoLink_SecondPart(m_linkTarget.Lock())); }
    [Rva(0x9598d0)] public override IEnumerator DoLink(Entity rawTarget) { return new _DoLink_d__29(0){__4__this=this,rawTarget=rawTarget}; }
    [Rva(0x959800)] public IEnumerator DoLink_SecondPart(Entity rawTarget) { return new _DoLink_SecondPart_d__30(0){__4__this=this,rawTarget=rawTarget}; }
    [Rva(0x95add0)] public void SetPullTime(Enemy target, float pullTime) { if((float)(m_pullForceLevel-target.massLevel)<=-2f)pullTime*=0.5f;currentTime=m_lifeTime-(FP)pullTime; }
    [Rva(0x95aa00)] public override void OnTick(FP deltaTime) {
        base.OnTick(deltaTime);
        if (hasReached)
            return;
        var standard = ability as AbilityStandard;
        if (standard == null)
        {
            DLog.LogError("NetCatcherProjectile need a Ability");
            return;
        }
        if (!_allowInputTargetDead)
        {
            if (standard.inputTarget.Value.Lock() == null || !m_isFirstPart)
                return;
            m_firstPullBackDestination = standard.inputTarget.Value.Lock().mapPosition;
        }
        else
        {
            var ptr = standard.inputTarget.Value;
            if (ptr.isValid)
                m_lastInputTargetMapPosition = ptr.Lock().mapPosition;
            if (m_isFirstPart)
                m_firstPullBackDestination = m_lastInputTargetMapPosition;
        }
    }
    [Rva(0x95b090)] public IEnumerator _DoPull(Enemy target, Vector2 destination, float duration, Func<bool> pullCond, bool stopAfterPulledBack) { return new __DoPull_d__33(0){__4__this=this,target=target,destination=destination,duration=duration,pullCond=pullCond,stopAfterPulledBack=stopAfterPulledBack}; }
    [Rva(0x959c90)] public Enemy GetEffectFollowTarget() { var a=ability as AbilityStandard;Enemy best=null;float nearest=0f;if(a!=null && a.castTargets!=null && a.castTargets.Count>0){for(int i=0;i<(a.castTargets?.Count??0);i++){var target=a.castTargets[i].Lock() as Enemy;if(target==null || !target.alive)continue;var p=target.mapPosition;var s=source.mapPosition;float x=p.x-s.x;float y=p.y-s.y;float sq=y*y+x*x;if(BattleUtil.CheckTargetWithinBlockRange(target,source as Character,true))return target;if(best==null || MathUtil.GT(nearest,sq)){best=target;nearest=sq;}}}return best; }
    [Rva(0x95b320)] public NetCatcherProjectile() { throw new NoImpl(0x95b320); }
    [Rva(0x95b050)] public bool _DoLink_b__29_0() { return m_isFirstPart; }
    [Rva(0x94e570)] public IEnumerator __n__0(Entity target) { return base.DoLink(target); }
    [Rva(0x95b060)] public bool _DoLink_SecondPart_b__30_0() { return m_isFirstPart == false; }

    public sealed partial class _DoLink_SecondPart_d__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Entity rawTarget;
        public NetCatcherProjectile __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_SecondPart_d__30(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x97c050)] public bool MoveNext()
        {
            if (__1__state != 0)
            {
                if (__1__state == 1 || __1__state == 2) __1__state = -1;
                return false;
            }
            __1__state = -1;
            Enemy target = rawTarget as Enemy;
            if (target == null)
            {
                __2__current = Yields.sharedWaitForFixedUpdate;
                __1__state = 1;
                return true;
            }
            NetCatcherProjectile owner = __4__this;
            if (owner.type == Projectile.Type.ONLY_GRAPHIC) return false;
            __2__current = owner._DoPull(target, owner.m_secondPullBackDestination, owner._secondPartTime, owner._DoLink_SecondPart_b__30_0, owner._stopAfterSecondPulledBack);
            __1__state = 2;
            return true;
        }
        [Rva(0x97c2b0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_SecondPart_d__30() { } // Placeholder: for subclasses and for loading snapshots
    }
}
