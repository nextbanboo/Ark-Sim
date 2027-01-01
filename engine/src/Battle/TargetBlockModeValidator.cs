using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TargetBlockModeValidator : Torappu.Battle.TargetValidator
{
    public Torappu.MotionMode _blockMode;

    [Rva(0xadbc90)] public override bool Validate(Torappu.Battle.Entity target) { var c = target as Character; if (c == null) return false; return c.blockMode == _blockMode; }
    [Rva(0xadbdd0)] public TargetBlockModeValidator() { throw new NoImpl(0xadbdd0); }
}
