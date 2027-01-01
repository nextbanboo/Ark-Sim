using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FilterGroupTagTargetValidator : TargetValidator
{
    public string[] _tags;

    [Rva(0xacf310)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var u=target as Character;if(u==null||u.data==null)return false;return u.data.CheckGroupTag(_tags); }
    [Rva(0xacf480)] public FilterGroupTagTargetValidator() { throw new NoImpl(0xacf480); }
}
