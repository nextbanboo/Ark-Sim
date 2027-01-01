using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class UnitAnimatorHooker : MonoBehaviour
{
    public abstract bool TryHookAnimation(string animKey, out string newAnimKey);
    public abstract bool ValidateAnimSwitchable(string sourceAnimName, string targetAnimName);
    [Rva(0x52c1c0)] public UnitAnimatorHooker() { }
}
