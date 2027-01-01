using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentTroop
{
    public List<PlayerSquadItem> slots;
    public Dictionary<string, PlayerSandboxV3CurrentChar> chars;
    public Dictionary<string, PlayerSandboxV3FoodInfo> food;
    public int maxRecruit;
    public int canRecruit;
    public List<string> currentRecruit;
    public List<string> removeChar;
    public PlayerSandboxV3DefendInfo defend;
    public int refreshPrice;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentTroop() { }
}
