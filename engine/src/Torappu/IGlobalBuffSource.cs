using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IGlobalBuffSource
{
    void OnGlobalBuffInit(Torappu.Battle.GlobalBuff globalBuff);
    void OnGlobalBuffRemoved(Torappu.Battle.GlobalBuff globalBuff);
}
