using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharRotationPreset
{
    public string name;
    public string background;
    public string homeTheme;
    public List<PlayerCharRotationSlot> slots;

    [Rva(0x52acc0)] public PlayerCharRotationPreset() { }
}
