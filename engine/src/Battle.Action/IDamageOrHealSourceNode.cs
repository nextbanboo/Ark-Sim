using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public partial interface IDamageOrHealSourceNode
{
    ActionPurposeMask purposeMask { get; }
    void PreprocessForProjectile(Entity source);
}
