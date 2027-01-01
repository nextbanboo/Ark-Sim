using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct SchedulerPreInitInfo
{
    public MapLayer mapLayer;
    public PlayerSide playerSide;
    public int? subIndex;
    public bool necessary;
    public Scheduler scheduler;
    public LevelData levelData;
    public IList<string> enabledHiddenGroups;
    public IList<string> disabledHiddenGroups;

}
