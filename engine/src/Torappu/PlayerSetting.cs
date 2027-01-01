using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSetting
{
    public PlayerSettingPerf settingPerf;
    public bool friendPrivate;

    [Rva(0x52acc0)] public PlayerSetting() { }
}
