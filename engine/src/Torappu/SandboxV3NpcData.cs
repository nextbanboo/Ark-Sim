using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3NpcData
{
    public string npcId;
    public string trapId;
    public int sortId;
    public SandboxV3NpcType npcType;
    public Dictionary<BattleDialogType, string> dialogIds;
    public List<int> npcLocation;
    public SharedConsts.Direction npcOrientation;
    public string picId;
    public string picName;
    public bool showPic;
    public int reactSkillIndex;

    [Rva(0x52acc0)] public SandboxV3NpcData() { }
}
