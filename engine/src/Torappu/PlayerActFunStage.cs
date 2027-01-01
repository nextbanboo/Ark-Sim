using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActFunStage
{
    public PlayerStageState state;
    public List<int> scores;

    [Rva(0x52acc0)] public PlayerActFunStage() { }
}
