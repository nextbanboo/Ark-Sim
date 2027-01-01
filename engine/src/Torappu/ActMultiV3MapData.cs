using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3MapData
{
    public string stageId;
    public string modeId;
    public int sortId;
    public List<string> missionIdList;
    public List<string> displayEnemyIdList;
    public string previewIconId;

    [Rva(0x52acc0)] public ActMultiV3MapData() { }
}
