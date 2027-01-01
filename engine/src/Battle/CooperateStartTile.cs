using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CooperateStartTile : DynamicBuffTileFixed, IUpdateable
{
    public const string DEFAULT_EFFECT_DIRECT = "down";
    public string _directEffectKey;
    public PlayerSide m_tilePlayerSide;
    public PlayerSide m_curPlayerSide;
    public Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode m_gameMode;
    public SharedConsts.Direction m_direct;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_tileEffect;
    public bool m_isPlayerDead;

    [Rva(0x904840)] public override void Init(TileData tileData, GridPosition pos) { throw new NoImpl(0x904840); }
    [Rva(0x904c70)] public void OnFixedUpdate(FP fixedDeltaTime) { }
    [Rva(0x904dc0)] public void _OnPlayerDying(object arg) { throw new NoImpl(0x904dc0); }
    [Rva(0x905090)] public void _OnPlayerRevive(object arg) { throw new NoImpl(0x905090); }
    [Rva(0x904cd0)] public void _GetModeAlive() { throw new NoImpl(0x904cd0); }
    [Rva(0x9051b0)] public CooperateStartTile() { throw new NoImpl(0x9051b0); }
}
