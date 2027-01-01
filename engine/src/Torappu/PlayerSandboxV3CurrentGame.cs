using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentGame
{
    public string nodeId;
    public PlayerSandboxV3GameState state;
    public PlayerSandboxV3CurrentInfo game;
    public PlayerSandboxV3CurrentMap map;
    public PlayerSandboxV3CurrentBand band;
    public PlayerSandboxV3CurrentTroop troop;
    public PlayerSandboxV3CurrentShop shop;
    public PlayerSandboxV3CurrentDayPassSettlement dailyReport;
    public PlayerSandboxV3CurrentBag bag;
    public PlayerSandboxV3CurrentEvent eventInfo;
    public SandboxV3EffectData effect;
    public PlayerSandboxV3CurrentSave save;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentGame() { }
}
