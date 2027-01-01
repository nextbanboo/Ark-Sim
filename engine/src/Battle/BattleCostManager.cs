using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleCostManager
{
    public BattleController m_controller;
    public float m_originCostIncreaseTime;
    public ListDict<PlayerSide, CostStatus> m_costStatusDict;
    public ListDict<PlayerSide, PrecisePeriodicTimer> m_costTimerDict;
    public ListDict<PlayerSide, PriorityQueue<BattleController.CostTimerModifier>> m_costTimerModifiers;
    public bool m_costAddLocked;
    public int m_costLockReason;
    public float m_negativeRecoveryMultiplier;
    public int m_deployCostPostDelta;
    public int m_deployCostPostDeltaMinCost;

    public bool isCostLocked
    {
        [Rva(0x6b94d0)] get { throw new NoImpl(0x6b94d0); }
    }
    public float costTimerPeriodTime
    {
        [Rva(0x6b9330)] get { throw new NoImpl(0x6b9330); }
    }
    public int deployCostPostDelta
    {
        [Rva(0x6b9470)] get { return m_deployCostPostDelta; }
    }
    public int deployCostPostDeltaMinCost
    {
        [Rva(0x6b9410)] get { return m_deployCostPostDeltaMinCost; }
    }
    [Rva(0x6b9120)] public BattleCostManager(BattleController controller) { throw new NoImpl(0x6b9120); }
    [Rva(0x6b6e30)] public CostStatus GetCostStatus(PlayerSide side) { throw new NoImpl(0x6b6e30); }
    [Rva(0x6b7a30)] public bool IsCostFull(PlayerSide side) { throw new NoImpl(0x6b7a30); }
    [Rva(0x6b7090)] public int GetCost(PlayerSide side) { throw new NoImpl(0x6b7090); }
    [Rva(0x6b84e0)] public int SetCost(int value, PlayerSide side) { throw new NoImpl(0x6b84e0); }
    [Rva(0x6b6a20)] public void AddCostCheatOnly(int delta, PlayerSide side) { throw new NoImpl(0x6b6a20); }
    [Rva(0x6b71b0)] public int GetMaxCost(PlayerSide side) { throw new NoImpl(0x6b71b0); }
    [Rva(0x6b87c0)] public int SetMaxCost(int value, PlayerSide side) { throw new NoImpl(0x6b87c0); }
    [Rva(0x6b7340)] public int GetMinCost(PlayerSide side) { throw new NoImpl(0x6b7340); }
    [Rva(0x6b89d0)] public int SetMinCost(int value, PlayerSide side, bool force) { throw new NoImpl(0x6b89d0); }
    [Rva(0x6b7980)] public bool IsCostEnough(int costToConsume, PlayerSide side) { return GetMinCost(side)<=GetCost(side)-costToConsume; }
    [Rva(0x6b7ac0)] public void LockCostIncreasement(bool isLock, CostLockReason reason) { throw new NoImpl(0x6b7ac0); }
    [Rva(0x6b7000)] public PrecisePeriodicTimer GetCostTimer(PlayerSide side) { return m_costTimerDict[side]; }
    [Rva(0x6b6f00)] public FP GetCostTimerProgress(PlayerSide side) { throw new NoImpl(0x6b6f00); }
    [Rva(0x6b7b70)] public bool ModifyCostIncreaseTime(float mulValue, PlayerSide side) { throw new NoImpl(0x6b7b70); }
    [Rva(0x6b8310)] public bool SetCostIncreaseTime(float value, PlayerSide side) { throw new NoImpl(0x6b8310); }
    [Rva(0x6b74d0)] public float GetNegativeRecoveryMultiplier() { return m_negativeRecoveryMultiplier; }
    [Rva(0x6b8b90)] public bool SetNegativeRecoveryMultiplier(float value) { throw new NoImpl(0x6b8b90); }
    [Rva(0x6b8740)] public void SetDeployCostPostDelta(LevelData.Options options) { throw new NoImpl(0x6b8740); }
    [Rva(0x6b6b50)] public bool AddCostTimerModifier(float mulValue, Entity source, int priority, bool costAddLocked, PlayerSide side) { throw new NoImpl(0x6b6b50); }
    [Rva(0x6b7d70)] public bool RemoveCostTimerModifier(Entity source, PlayerSide side) { throw new NoImpl(0x6b7d70); }
    [Rva(0x6b8e40)] public void _RefreshCostTimerModifier(PlayerSide side) { throw new NoImpl(0x6b8e40); }
    [Rva(0x6b8c30)] public void UpdateCost(FP fixedDeltaTime, PlayerSide side) { if(m_costLockReason!=0)return;int value=GetCost(side);if(value>=GetMaxCost(side))return;var timer=GetCostTimer(side);if(!timer.isValid)return;if(value<0)fixedDeltaTime*=(FP)m_negativeRecoveryMultiplier;timer.Update(fixedDeltaTime);while(timer.isReady){SetCost(++value,side);timer.Next();} }
    [Rva(0x6b7530)] public void InitCostForSide(PlayerSide side, int maxCost, int minCost, int initialCost, int initMinCostUp, int initCostUp, float costIncreaseTime) { throw new NoImpl(0x6b7530); }
    [Rva(0x6b7fd0)] public void Reset() { throw new NoImpl(0x6b7fd0); }
    protected BattleCostManager() { } // Placeholder: for subclasses and for loading snapshots
}
