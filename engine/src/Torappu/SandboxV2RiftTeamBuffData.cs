using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2RiftTeamBuffData
{
    public string teamId;
    public string teamName;
    public int buffLevel;
    public string buffDesc;
    public string teamSmallIconId;
    public string teamBigIconId;
    public string teamDesc;
    public string teamBgId;

    [Rva(0x52acc0)] public SandboxV2RiftTeamBuffData() { }
}
