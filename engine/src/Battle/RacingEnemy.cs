using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RacingEnemy : Enemy
{
    public List<int> m_checkedCheckpoints;
    public int m_finishedRoundCount;
    public ObjectPtr<Entity> m_magnetTarget;
    public FP m_magnetSpeed;
    public Torappu.Battle.Racing.RacingMoveController m_racingMoveController;
    public Tile m_lastValidTile;
    public Torappu.Battle.Racing.RacingAttributesData m_attributesData;
    public EventPool<RacingEvent> m_racingEvPool;
    public RacingMode m_currentRacingMode;
    public bool m_ignoreCollisionSpeedLoss;
    public PeriodicTimer m_autoUseItemTimer;
    public Torappu.Battle.Racing.RacingEnemyData m_racingData;
    public BattleTweenMgr.Tween m_falldownTween;

    public Torappu.Battle.Racing.RacingEnemyData racingData
    {
        [Rva(0x977860)] get { return m_racingData; }
    }
    public FP racingMaxMoveSpeed
    {
        [Rva(0x977af0)] get { throw new NoImpl(0x977af0); }
    }
    public FP racingAcceleration
    {
        [Rva(0x977790)] get { throw new NoImpl(0x977790); }
    }
    public FP racingMaxHp
    {
        [Rva(0x977a30)] get { throw new NoImpl(0x977a30); }
    }
    public FP racingEndurance
    {
        [Rva(0x9778c0)] get { throw new NoImpl(0x9778c0); }
    }
    public FP racingMassLevel
    {
        [Rva(0x977990)] get { throw new NoImpl(0x977990); }
    }
    public FP racingMoveSpeed
    {
        [Rva(0x977bc0)] get { throw new NoImpl(0x977bc0); }
    }
    public FP moveSpeedAttribute
    {
        [Rva(0x9776b0)] get { throw new NoImpl(0x9776b0); }
    }
    public RacingMode racingMode
    {
        [Rva(0x977b60)] get { return m_currentRacingMode; }
    }
    public Torappu.Battle.Racing.RacingAttributesData racingAttributes
    {
        [Rva(0x977800)] get { return m_attributesData; }
    }
    public bool ignoreCollisionSpeedLoss
    {
        [Rva(0x977650)] get { return m_ignoreCollisionSpeedLoss; }
        [Rva(0x978020)] set { m_ignoreCollisionSpeedLoss = value; }
    }
    public override bool onlyCollideWhenUnbalance
    {
        [Rva(0x977730)] get { return false; }
    }
    public override bool updateHpColor
    {
        [Rva(0x977ec0)] get { return true; }
    }
    public override Color hpColor
    {
        [Rva(0x977570)] get { throw new NoImpl(0x977570); }
    }
    public EventPool<RacingEvent> racingEvPool
    {
        [Rva(0x977930)] get { return m_racingEvPool; }
    }
    public override Vector2 velocity
    {
        [Rva(0x977f20)] get { throw new NoImpl(0x977f20); }
    }
    public int finishedRoundCount
    {
        [Rva(0x977510)] get { return m_finishedRoundCount; }
    }
    public FP racingProgress
    {
        [Rva(0x977cb0)] get { throw new NoImpl(0x977cb0); }
    }
    public int ranking { get; set; }
    public int reverseRanking { get; set; }
    [Rva(0x974290)] public SandboxV2RacingItemInfo GetCurrentItem() { throw new NoImpl(0x974290); }
    [Rva(0x9755f0)] public void UseCurrentItem() { throw new NoImpl(0x9755f0); }
    [Rva(0x975020)] public void SetMagnetTarget(Entity target, FP speed) { throw new NoImpl(0x975020); }
    [Rva(0x975390)] public void SwitchRacingMode(RacingMode mode) { throw new NoImpl(0x975390); }
    [Rva(0x974de0)] public void OnTakeForce(RacingCollisionContext context) { throw new NoImpl(0x974de0); }
    [Rva(0x974b20)] public void OnOutputForce(RacingCollisionContext context) { throw new NoImpl(0x974b20); }
    [Rva(0x974720)] public void OnCollision(RacingEnemy another) { throw new NoImpl(0x974720); }
    [Rva(0x974920)] public void OnCollision(Tile tile) { throw new NoImpl(0x974920); }
    [Rva(0x973db0)] public void CheckCheckpoint(int checkpointId) { throw new NoImpl(0x973db0); }
    [Rva(0x9750f0)] public override void Spawn(LevelData.EnemyData data, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, Route route, Options options) { throw new NoImpl(0x9750f0); }
    [Rva(0x9738e0)] public override void AssignDynamicAbility(IList<DynamicAbilityData> dynamicAbilities) { throw new NoImpl(0x9738e0); }
    [Rva(0x9744b0)] public override void OnBorn() { throw new NoImpl(0x9744b0); }
    [Rva(0x974c50)] public override void OnRootTileChanged(Tile newTile, Tile oldTile) { throw new NoImpl(0x974c50); }
    [Rva(0x974140)] public override bool FallDown(Tile tile, MotionMode mode) { throw new NoImpl(0x974140); }
    [Rva(0x974bc0)] public override void OnReset() { throw new NoImpl(0x974bc0); }
    [Rva(0x974e80)] public override void OnTick(FP fixedDeltaTime) { throw new NoImpl(0x974e80); }
    [Rva(0x974f40)] public override void PreloadSpecialAudioSignals(string unitId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x974f40); }
    [Rva(0x975680)] public bool _CheckValidTile(Tile tile) { throw new NoImpl(0x975680); }
    [Rva(0x976470)] public void _OnRacingEnemyFallDown(MotionMode motionMode) { throw new NoImpl(0x976470); }
    [Rva(0x976080)] public void _DoCollisionWithEnemyInternal(RacingEnemy another) { throw new NoImpl(0x976080); }
    [Rva(0x976220)] public void _DoCollisionWithTileInternal(Tile tile) { throw new NoImpl(0x976220); }
    [Rva(0x975a60)] public void _DoCollisionInternal(Vector2 kbDir, float force, FP speedLoss, FP hpLoss) { throw new NoImpl(0x975a60); }
    [Rva(0x9758a0)] public void _DoCollisionHpLoss(FP hpLoss) { throw new NoImpl(0x9758a0); }
    [Rva(0x975f30)] public void _DoCollisionSpeedLoss(FP speedLoss) { throw new NoImpl(0x975f30); }
    [Rva(0x977170)] public void _UpdateRacingAttributes(bool init) { throw new NoImpl(0x977170); }
    [Rva(0x976870)] public void _TryUpdateAttribute(AttributeType attributeType, FP value) { throw new NoImpl(0x976870); }
    [Rva(0x975790)] public void _ClearMoveVelocity() { throw new NoImpl(0x975790); }
    [Rva(0x976ec0)] public void _UpdateMoveSpeed(FP fixedDeltaTime) { throw new NoImpl(0x976ec0); }
    [Rva(0x9763c0)] public void _DoUpdateMoveSpeed(FP newMoveSpeed) { throw new NoImpl(0x9763c0); }
    [Rva(0x976cb0)] public void _UpdateMagnet() { throw new NoImpl(0x976cb0); }
    [Rva(0x976990)] public void _UpdateAutoUseItem(FP deltaTime) { throw new NoImpl(0x976990); }
    [Rva(0x977350)] public RacingEnemy() { throw new NoImpl(0x977350); }
    [Rva(0x9755b0)] public void __OnRacingEnemyFallDown_b__79_1() { throw new NoImpl(0x9755b0); }

    public enum RacingEvent
    {
        ON_SWITCH_RACING_MODE = 0,
        COLLISION_WITH_ENEMY = 1,
        COLLISION_WITH_TILE = 2,
        ON_TAKE_FORCE = 3,
        ON_OUTPUT_FORCE = 4,
    }

    public partial class RacingCollisionContext
    {
        public RacingEnemy target;
        public RacingEnemy source;
        public Tile tile;
        public int forceLevel;
        public float force;
        public FP speedLoss;
        public FP hpLoss;

        [Rva(0x52acc0)] public RacingCollisionContext() { }
    }

    public enum RacingMode
    {
        Racing = 0,
        Recover = 1,
    }
}
