using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelTipsData
{
    public string id;
    public string txt;
    public int weight;
    public List<string> modeIds;

    [Rva(0x52acc0)] public ActivityEnemyDuelTipsData() { }
}
