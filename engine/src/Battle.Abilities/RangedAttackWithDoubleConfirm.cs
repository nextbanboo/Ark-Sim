using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RangedAttackWithDoubleConfirm : RangedAttack
{
    public bool m_hasFirstConfirm;
    public Vector2? m_cachedPosition;
    public bool _checkCanUseAbilityFlag;
    public bool _useCachedPositionForced;

    [Rva(0xf97030)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { if(_checkCanUseAbilityFlag&&!owner.canUseAtkOrCbt){finishCb?.Invoke(this,FinishReason.INTERRUPTED,false);_ResetDoubleConfirm();return false;}if(!m_hasFirstConfirm){m_hasFirstConfirm=true;if(target.isValid)m_cachedPosition=target.mapPosition;finishCb?.Invoke(this,FinishReason.NORMAL_EXIT,false);return true;}bool result=base.CastToTarget(_useCachedPositionForced?null:target,finishCb,firstAttack);_ResetDoubleConfirm();return result; }
    [Rva(0xf97200)] public override Vector2 GetCastDirectlyMapPosition() { return m_cachedPosition.HasValue?m_cachedPosition.Value:base.GetCastDirectlyMapPosition(); }
    [Rva(0xf972b0)] public override void Reset() { base.Reset();m_hasFirstConfirm=false;m_cachedPosition=null; }
    [Rva(0xf97370)] public void _ResetDoubleConfirm() { m_hasFirstConfirm=false;m_cachedPosition=null; }
    [Rva(0xf973e0)] public RangedAttackWithDoubleConfirm() { throw new NoImpl(0xf973e0); }
}
