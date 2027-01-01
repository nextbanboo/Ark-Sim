using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ExtraBattleLogDataKey
{
    public string description;
    public string sourceId;
    public string sourceMode;
    public string enemyId;
    public string enemyApplyWay;
    public string projectileName;
    public string abilityName;
    public string enemyLevelType;
    public List<string> enemyTag;
    public string logAlias;

    [Rva(0x52acc0)] public ExtraBattleLogDataKey() { }
}
