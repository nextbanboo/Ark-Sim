using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxArchiveMusicUnlockData
{
    public string musicId;
    public string unlockCondDesc;

    [Rva(0x52acc0)] public SandboxArchiveMusicUnlockData() { }
}
