using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentInfo
{
    public long idx;
    public long openTs;
    public string difficultyId;
    public int npcInstId;
    public int day;
    public string weather;
    public SharedConsts.Direction windDir;
    public int power;
    public int pros;
    public int aesth;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentInfo() { }
}
