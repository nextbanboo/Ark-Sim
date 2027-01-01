using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IAbilityAttachment
{
    void Apply(Entity target, Entity owner, Ability ability, Blackboard blackboard);
}
