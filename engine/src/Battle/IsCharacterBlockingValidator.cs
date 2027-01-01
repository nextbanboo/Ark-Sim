using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class IsCharacterBlockingValidator : Torappu.Battle.TargetValidator
{

    [Rva(0xad3f00)] public override bool Validate(Torappu.Battle.Entity target) { var c = target as Character; if (c == null || !base.Validate(target)) return false; return CollectionExtensions.SafeCount(c.blockedEnemies) > 0; }
    [Rva(0xad4070)] public IsCharacterBlockingValidator() { throw new NoImpl(0xad4070); }
}
