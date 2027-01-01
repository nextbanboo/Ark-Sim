using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class InAttackRangeTargetValidator : TargetValidator
{
    public const int DEFAULT_MODE_INDEX = 0;

    [Rva(0xad37c0)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var c=owner as Character;if(c==null||c.data==null)return false;var id=c.GetRangeIdByModeIndex(0);return id!=null&&LitePhysicsUtil.CheckOverlapInBox(id,target,c,c.direction); }
    [Rva(0xad3990)] public InAttackRangeTargetValidator() { throw new NoImpl(0xad3990); }
}
