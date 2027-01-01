using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeStageEarn
{
    public int exp;
    public int populationMax;
    public int squadCapacity;
    public int hp;
    public int shield;
    public int maxHpUp;

    [Rva(0x52acc0)] public RoguelikeStageEarn() { }
}
