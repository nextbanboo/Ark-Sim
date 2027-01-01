using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IRuntimeDynamicAbilitySource
{
    void OnFailed(Unit unit);
    void OnSuccess(Unit unit, IEnumerable<Ability> abilities, bool atRoot);
}
