using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FilterBuffTargetValidator : TargetValidator
{
    public bool _excludeKey;
    public string[] _buffs;
    public bool _filterBuffSource;
    public bool _hostAsTarget;

    [Rva(0xacf090)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var u=target as Unit;if(_hostAsTarget)u=u.FetchHost() as Unit;if(u==null)return false;bool match=_filterBuffSource?u.CheckOneOfFilterBuffsFromCertainSource(_buffs,owner):u.CheckOneOfFilterBuffs(_buffs);return _excludeKey?!match:match; }
    [Rva(0xacf270)] public FilterBuffTargetValidator() { throw new NoImpl(0xacf270); }
}
