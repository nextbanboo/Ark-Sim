using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBuffSource
{
    void GatherBuffs(List<BuffData> results);
}
