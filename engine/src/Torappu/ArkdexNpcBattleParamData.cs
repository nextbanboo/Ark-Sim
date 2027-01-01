using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexNpcBattleParamData
{
    public int npcBattleId;
    public string modeId;

    [Rva(0x52acc0)] public ArkdexNpcBattleParamData() { }
}
