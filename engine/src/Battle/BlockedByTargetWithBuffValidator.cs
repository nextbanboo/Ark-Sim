using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedByTargetWithBuffValidator : TargetValidator
{
    public bool _excludeKey;
    public string[] _buffs;
    public bool _filterBuffSource;

    [Rva(0xab64f0)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var e=target as Enemy;if(e==null)return false;var b=e.blocker;if(b==null)return _excludeKey;bool match=_filterBuffSource?b.CheckOneOfFilterBuffsFromCertainSource(_buffs,owner):b.CheckOneOfFilterBuffs(_buffs);return _excludeKey?!match:match; }
    [Rva(0xab66e0)] public BlockedByTargetWithBuffValidator() { throw new NoImpl(0xab66e0); }
}
