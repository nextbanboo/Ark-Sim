using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexItemEffectData
{
    public int itemNumId;
    public string buff;
    public string activeDesc;
    public Blackboard blackboard;

    [Rva(0x52acc0)] public ArkdexItemEffectData() { }
}
