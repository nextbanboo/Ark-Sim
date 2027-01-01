using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV2Summary
{
    public int day;
    public bool inChallenge;
    public int seasonType;

    [Rva(0x52acc0)] public PlayerSandboxV2Summary() { }
}
