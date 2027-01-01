using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BattleActivityMeta
{
    public string activityId;
    public bool overrideBattleFinish;
    public DataBundle meta;
    public bool backAsHomeAct;

    [Rva(0x60ec20)] public bool IsEmpty() { return string.IsNullOrEmpty(activityId); }
}
