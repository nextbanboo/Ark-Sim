using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActFun4
{
    public Dictionary<string, PlayerActFun4Stage> stages;
    public Dictionary<string, int> liveEndings;
    public int tokenLevel;
    public int fansNum;
    public int posts;
    public Dictionary<string, PlayerActFun4Mission> missions;

    [Rva(0x52acc0)] public PlayerActFun4() { }
}
