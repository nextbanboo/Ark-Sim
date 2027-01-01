using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexNpcPixelData
{
    public string npcPixelId;
    public string npcPixelIcon;
    public string npcPixelName;
    public string npcLockedToast;

    [Rva(0x52acc0)] public ArkdexNpcPixelData() { }
}
