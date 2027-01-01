using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharRotation
{
    public string currentPresetId;
    public bool presetRandomized;
    public Dictionary<string, PlayerCharRotationPreset> presets;

    [Rva(0x52acc0)] public PlayerCharRotation() { }
}
