using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public sealed partial class GlobalEnvSystem : MonoBehaviour, IBuffSource, IEffectSource, IActionNodeSource, IProjectileSource
{
    public EnvEventExecutor[] m_envExecutors;
    public EnvManager[] m_envManagers;
    public Dictionary<Type, EnvManager> m_envManagerMap;
    public IAutoRelease m_autoReleaseHandler;
    public bool m_isComponentCollected;
    public Blackboard m_blackboard;
    public string m_id;
    public SideType _sideType;
    public Blackboard.DataPair[] _blackboard;
    public LifeTimeSetting _lifeTimeSetting;

    public bool isGlobalDisabled
    {
        [Rva(0x7906f0)] get { throw new NoImpl(0x7906f0); }
    }
    public SideType side
    {
        [Rva(0x790830)] get { return _sideType; }
    }
    public string id
    {
        [Rva(0x790690)] get { return m_id; }
    }
    public bool allowAutoLoad
    {
        [Rva(0x790500)] get { throw new NoImpl(0x790500); }
    }
    public Blackboard blackboard
    {
        [Rva(0x790570)] get { return m_blackboard; }
    }
    public EnvEventExecutor[] envExecutors
    {
        [Rva(0x7905d0)] get { _EnsureExecutorsAndManagers(); return m_envExecutors; }
    }
    public EnvManager[] envManagers
    {
        [Rva(0x790630)] get { throw new NoImpl(0x790630); }
    }
    [Rva(0x78f320)] public void OnInit(string id, Blackboard overrideBlackboard) { throw new NoImpl(0x78f320); }
    [Rva(0x78f7a0)] public void OnPostInit() { throw new NoImpl(0x78f7a0); }
    [Rva(0x790110)] public void _EnsureExecutorsAndManagers()
    {
        if (m_isComponentCollected) return;
        m_envExecutors = GetComponentsInChildren<EnvEventExecutor>();
        m_envManagers = GetComponentsInChildren<EnvManager>();
        m_envManagerMap = new Dictionary<Type, EnvManager>();
        if (m_envExecutors == null) m_envExecutors = new EnvEventExecutor[0];
        if (m_envManagers == null) m_envManagers = new EnvManager[0];
        else foreach (var manager in m_envManagers) m_envManagerMap[manager.GetType()] = manager;
        m_isComponentCollected = true;
    }
    [Rva(0x790320)] public void _MergeAndInitBlackboard(Blackboard overrideBlackboard) { throw new NoImpl(0x790320); }
    [Rva(0x78fa50)] public void OnTick(FP deltaTime)
    {
        _EnsureExecutorsAndManagers();
        int managers = m_envManagers?.Length ?? 0;
        for (int i = 0; i < managers; ++i)
        {
            _EnsureExecutorsAndManagers();
            m_envManagers[i].OnTick(deltaTime);
        }
        _EnsureExecutorsAndManagers();
        int executors = m_envExecutors?.Length ?? 0;
        for (int i = 0; i < executors; ++i)
        {
            _EnsureExecutorsAndManagers();
            m_envExecutors[i].OnTick(deltaTime);
        }
    }
    [Rva(0x78ffd0)] public void Trigger(object param) { _EnsureExecutorsAndManagers(); foreach (var m in m_envManagers) m.OnTrigger(param); }
    [Rva(0x78fd60)] public void OnTutorialCommand(Torappu.AVG.Command command) { throw new NoImpl(0x78fd60); }
    [Rva(0x78fea0)] public void OnTutorialStoryEnd() { throw new NoImpl(0x78fea0); }
    public T GetManager<T>() where T : EnvManager
    {
        return m_envManagerMap.TryGetValue(typeof(T), out var manager) ? manager as T : null;
    }
    public void OnEnvEvent<T>(T value, string status) { throw new NoImpl(0x0); }
    [Rva(0x78ed70)] public void OnEnvChanged(Tile tile, string status) { throw new NoImpl(0x78ed70); }
    [Rva(0x78eeb0)] public void OnEnvChanged(Tile tile, int status) { throw new NoImpl(0x78eeb0); }
    [Rva(0x78ea10)] public void OnEnvChanged(Entity target, string status, Entity sourceNullable) { if (target == null || !target.isValid)
            return;
        if (target.alive)
        {
            foreach (var e in envExecutors)
                e.OnEnvChanged(status, target, sourceNullable);
            return;
        }
        var unit = target as Unit;
        if (unit != null && unit.isDummy)
            foreach (var e in envExecutors)
                e.OnEnvChangedOnDummy(unit, status);
        foreach (var e in envExecutors)
            if (e.allowNotAliveTarget)
                e.OnEnvChanged(status, target, sourceNullable); }
    [Rva(0x78e590)] public void OnEnvChanged(string status) { throw new NoImpl(0x78e590); }
    [Rva(0x78e6e0)] public void OnEnvChanged(IList<Tile> tiles, string status) { throw new NoImpl(0x78e6e0); }
    [Rva(0x78e360)] public void OnEnvChanged(IList<Entity> entities, string status) { throw new NoImpl(0x78e360); }
    [Rva(0x78eff0)] public void OnEnvChanged(Tile tile, Entity entity, string status) { throw new NoImpl(0x78eff0); }
    [Rva(0x78f080)] public void OnEnvChanged(IList<ObjectPtr<Entity>> entities, string status) { throw new NoImpl(0x78f080); }
    [Rva(0x78da10)] public void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x78da10); }
    [Rva(0x78df60)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x78df60); }
    [Rva(0x78dd60)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x78dd60); }
    [Rva(0x78db60)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x78db60); }
    [Rva(0x78d960)] public bool CanAutoDispose()
    {
        return m_autoReleaseHandler != null && m_autoReleaseHandler.isEnabled && m_autoReleaseHandler.CanDispose();
    }
    [Rva(0x78e140)] public void OnDestroy() { throw new NoImpl(0x78e140); }
    [Rva(0x790450)] public GlobalEnvSystem() { throw new NoImpl(0x790450); }

    public abstract partial class Behaviour : MonoBehaviour, IBuffSource, IEffectSource, IActionNodeSource
    {
        public Map m_map;

        public GlobalEnvSystem system { get; set; }
        public Blackboard blackboard
        {
            [Rva(0x7b1fe0)] get { return system.m_blackboard; }
        }
        public Map map
        {
            [Rva(0x7b2090)] get { throw new NoImpl(0x7b2090); }
        }
        [Rva(0x7b1e70)] public virtual void Init(GlobalEnvSystem system) { this.system = system; }
        [Rva(0x7a1280)] public virtual void OnPostInit() { }
        [Rva(0x7a1220)] public virtual void GatherEffects(List<string> effects) { }
        [Rva(0x7b1e10)] public virtual void GatherBuffs(List<BuffData> buffs) { }
        [Rva(0x7b1db0)] public virtual void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { }
        [Rva(0x7a12e0)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x7b1f20)] public virtual void OnEnvDestroy() { }
        [Rva(0x7b1f80)] public Behaviour() { throw new NoImpl(0x7b1f80); }
    }

    public partial interface IAutoRelease
    {
        bool isEnabled { get; }
        bool CanDispose();
    }

    public partial class LifeTimeSetting
    {
        public bool allowAutoLoad;
        public Behaviour autoReleaseBehaviour;

        [Rva(0x52acc0)] public LifeTimeSetting() { }
    }

    public partial class EnvEventExecutor : Behaviour
    {
        public bool _allowNotAliveTarget;

        public bool allowNotAliveTarget
        {
            [Rva(0x7b2520)] get { return _allowNotAliveTarget; }
        }
        public Context context
        {
            [Rva(0x7b2580)] get { return BattleController.instance.context; }
        }
        public virtual void OnEnvEvent<T>(T value, string status) { throw new NoImpl(0x0); }
        [Rva(0x7b2400)] public virtual void OnEnvChanged(Tile tileNotNull, string status) { }
        [Rva(0x7b2310)] public virtual void OnEnvChanged(string status, Entity target, Entity sourceNullable) { }
        [Rva(0x7b2210)] public virtual void OnEnvChangedOnDummy(Unit unit, string status) { }
        [Rva(0x7b2290)] public virtual void OnEnvChanged(Tile tile, int param) { }
        [Rva(0x7b23a0)] public virtual void OnEnvChanged(string status) { }
        [Rva(0x7b2480)] public EnvEventExecutor() { throw new NoImpl(0x7b2480); }
    }

    public partial class EnvManager : Behaviour
    {
        public object _metadata;

        public virtual IEnumerable<BattleEventGroup> eventGroups
        {
            [Rva(0x79a560)] get { throw new NoImpl(0x79a560); }
        }
        public Map map
        {
            [Rva(0x7b2e30)] get { return Map.instance; }
        }
        [Rva(0x7b2600)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x7b2600); }
        [Rva(0x7b28c0)] public override void OnEnvDestroy() { throw new NoImpl(0x7b28c0); }
        [Rva(0x79a500)] public virtual void OnTrigger(object param) { }
        [Rva(0x7a1340)] public virtual void OnTutorialCommand(Torappu.AVG.Command command) { }
        [Rva(0x7a13a0)] public virtual void OnTutorialStoryEnd() { }
        [Rva(0x7b2ba0)] public void _FetchMetaDataFromGameMode() { throw new NoImpl(0x7b2ba0); }
        [Rva(0x7b2d90)] public EnvManager() { throw new NoImpl(0x7b2d90); }

        public partial class BattleEventGroup
        {
            public BattleEvent battleEvent;
            public EventPool.EventCallbackDelegate onBattleEvent;

            [Rva(0x52acc0)] public BattleEventGroup() { }
        }
    }
}
