using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharPatch
{
    public string skinId;
    public int defaultSkillIndex;
    public PlayerCharSkill[] skills;
    public string currentEquip;
    public ListDict<string, PlayerCharEquipInfo> equip;

    [Rva(0x52acc0)] public PlayerCharPatch() { }
}
