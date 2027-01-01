using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3
{
    public PlayerSandboxV3CurrentGame current;
    public PlayerSandboxV3Game game;
    public PlayerSandboxV3Map map;
    public PlayerSandboxV3Npc npc;
    public PlayerSandboxV3QuestGroup quest;
    public PlayerSandboxV3Basement basement;
    public PlayerSandboxV3Dungeon dungeon;
    public PlayerSandboxV3Development development;
    public Dictionary<string, PlayerSandboxV3Band> band;
    public PlayerSandboxV3Inventory inventory;
    public PlayerSandboxV3Collect collect;

    [Rva(0x225eb90)] public PlayerSandboxV3() { throw new NoImpl(0x225eb90); }
}
