using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleVoiceData
{
    public float crossfade;
    public float minTimeDeltaForEnemyEncounter;
    public int minSpCostForImportantPassiveSkill;
    public List<BattleVoiceOption> voiceTypeOptions;

    [Rva(0x2464510)] public BattleVoiceData() { throw new NoImpl(0x2464510); }
}
