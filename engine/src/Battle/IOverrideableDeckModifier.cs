using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IOverrideableDeckModifier
{
    bool overrideValid { get; set; }
    string overrideKey { get; }
    FP overridePriority { get; }
}
