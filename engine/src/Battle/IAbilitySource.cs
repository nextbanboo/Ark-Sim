using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IAbilitySource
{
    void GatherAbilities(string hostId, string tmplId, List<string> abilities);
}
