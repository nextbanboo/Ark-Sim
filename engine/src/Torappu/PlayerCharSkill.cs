using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharSkill
{
    public bool unlock;
    public string skillId;
    public int specializeLevel;

    [Rva(0x52acc0)] public PlayerCharSkill() { }
}
