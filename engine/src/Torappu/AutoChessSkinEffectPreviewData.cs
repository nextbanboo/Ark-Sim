using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinEffectPreviewData
{
    public string effectId;
    public int sortId;
    public string title;
    public string iconId;
    public string desc;

    [Rva(0x52acc0)] public AutoChessSkinEffectPreviewData() { }
}
