using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2EventEffectData
{
    public string eventEffectId;
    public string buffId;
    public int duration;
    public string desc;

    [Rva(0x52acc0)] public SandboxV2EventEffectData() { }
}
