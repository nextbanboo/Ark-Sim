using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRecalRuneSeason
{
    public Dictionary<string, PlayerRecalRuneStage> stage;
    public PlayerRecalRuneReward reward;

    [Rva(0x225cbb0)] public PlayerRecalRuneSeason() { throw new NoImpl(0x225cbb0); }
}
