using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2NpcData
{
    public string npcId;
    public string trapId;
    public SandboxV2NpcType npcType;
    public Dictionary<BattleDialogType, string> dialogIds;
    public List<int> npcLocation;
    public SharedConsts.Direction npcOrientation;
    public string picId;
    public string picName;
    public bool showPic;
    public int reactSkillIndex;

    [Rva(0x52acc0)] public SandboxV2NpcData() { }
}
