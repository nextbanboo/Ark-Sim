using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IDrawableRange
{
    bool isExtendable
    {
        [Rva(0x522190)] get { return default; }
    }
    Ability ability { get; }
    bool CheckTargetIn(ILocatable target);
    [Rva(0x760610)] bool CheckTargetInOriginRange(ILocatable target) { return CheckTargetIn(target); }
}
