using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexNpcDuelCreatureData
{
    public int creatureNumId;
    public int traitMask;

    [Rva(0x52acc0)] public ArkdexNpcDuelCreatureData() { }
}
