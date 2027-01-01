using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IShieldSource
{
    bool hasShield { get; }
    Entity.ShieldUIController.ShieldData CalculateShieldData();
}
