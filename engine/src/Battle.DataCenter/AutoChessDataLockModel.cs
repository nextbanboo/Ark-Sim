using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.DataCenter;

public partial class AutoChessDataLockModel : AutoChessDataCenter.AutoChessDataModelBase
{
    public const string PLAYER_DEAD_STATE_LOCK_KEY = "player_dead_no_ob";
    public bool m_enable;
    public EnableStateWithKey m_dataLocker;
    public bool lockedOnPlayerDead;

    public override bool ignoreDataLock
    {
        [Rva(0xbb3ad0)] get { return true; }
    }
    public bool locked
    {
        [Rva(0xbb3b30)] get { throw new NoImpl(0xbb3b30); }
    }
    [Rva(0xbb34d0)] public void UpdateData(Torappu.Battle.AutoChess.SettleData settleData) { throw new NoImpl(0xbb34d0); }
    [Rva(0xbb3550)] public void UpdateState() { throw new NoImpl(0xbb3550); }
    [Rva(0xbb3790)] public void _RefreshSelfPlayerState(Torappu.Battle.AutoChess.AutoChessPlayerDataModel playerDataModel) { throw new NoImpl(0xbb3790); }
    [Rva(0xbb3930)] public void _SetAutoChessDataLock(string key, bool isEnable) { throw new NoImpl(0xbb3930); }
    [Rva(0xbb39e0)] public AutoChessDataLockModel() { throw new NoImpl(0xbb39e0); }
}
