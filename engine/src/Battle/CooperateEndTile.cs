using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CooperateEndTile : DynamicBuffTileFixed, IUpdateable
{
    public const string DEFAULT_EFFECT_DIRECT = "down";
    public string _directEffectKey;
    public PlayerSide m_curPlayerSide;
    public PlayerSide m_tilePlayerSide;
    public Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode m_gameMode;
    public SharedConsts.Direction m_direct;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_tileEffect;
    public bool m_isPlayerDead;

    public override int modeIndex
    {
        [Rva(0x904780)] get { return -1; }
    }
    public PlayerSide tilePlayerSide
    {
        [Rva(0x9047e0)] get { return m_tilePlayerSide; }
    }
    [Rva(0x903b70)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x903b70); }
    [Rva(0x904080)] public void OnFixedUpdate(FP fixedDeltaTime) { }
    [Rva(0x9040f0)] public void _GetModeAlive() { throw new NoImpl(0x9040f0); }
    [Rva(0x904240)] public void _OnPlayerDying(object arg) { throw new NoImpl(0x904240); }
    [Rva(0x904510)] public void _OnPlayerRevive(object arg) { throw new NoImpl(0x904510); }
    [Rva(0x9046b0)] public CooperateEndTile() { throw new NoImpl(0x9046b0); }
}
