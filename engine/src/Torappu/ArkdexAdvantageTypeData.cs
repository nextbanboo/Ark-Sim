using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexAdvantageTypeData
{
    public string advantageType;
    public int sortId;
    public string name;
    public string typeIcon;
    public string entryEffectKey;
    public Dictionary<string, float> damageScaleMap;

    [Rva(0x2373080)] public ArkdexAdvantageTypeData() { throw new NoImpl(0x2373080); }
}
