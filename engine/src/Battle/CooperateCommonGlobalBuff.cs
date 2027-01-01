using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CooperateCommonGlobalBuff : GlobalBuff
{
    public float _reviveInterval;
    public int _reviveLifePoint;
    public Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode m_gameMode;
    public PeriodicTimer m_intervalTicker;
    public PlayerSide m_dyingSide;

    public FP reviveInterval
    {
        [Rva(0x76e810)] get { throw new NoImpl(0x76e810); }
    }
    public FP curReviveRemainingTime
    {
        [Rva(0x76e760)] get { throw new NoImpl(0x76e760); }
    }
    [Rva(0x76ddc0)] public override void OnInit(LevelData.GlobalBuffData data) { throw new NoImpl(0x76ddc0); }
    [Rva(0x76e060)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x76e060); }
    [Rva(0x76e400)] public int _GetReviveLifePoint(int currentLife) { throw new NoImpl(0x76e400); }
    [Rva(0x76e570)] public void _OnCooperateLifeZero(object arg) { throw new NoImpl(0x76e570); }
    [Rva(0x76e360)] public void _BeforeResting(object arg) { throw new NoImpl(0x76e360); }
    [Rva(0x76e690)] public CooperateCommonGlobalBuff() { throw new NoImpl(0x76e690); }
}
