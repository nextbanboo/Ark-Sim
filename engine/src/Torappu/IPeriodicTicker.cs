using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IPeriodicTicker
{
    bool isReady { get; }
    void Reset(bool waitFirstPeriod);
    void Reset(int newPeriod, bool waitFirstPeriod);
    bool Tick();
    bool Next();
}
