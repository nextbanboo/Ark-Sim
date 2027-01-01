using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TargetValidator : MonoBehaviour
{
    public TargetOptions _targetOptions;
    public ObjectPtr<Entity> m_owner;
    public bool m_ignoreTargetSide;
    public bool m_inited;

    public Entity owner
    {
        [Rva(0xadca80)] get { return m_owner.Lock(); }
    }
    [Rva(0xadc7a0)] public virtual void SetData(Entity owner, Blackboard blackboard, bool ignoreTargetSide) { m_owner=owner;m_ignoreTargetSide=ignoreTargetSide;_targetOptions.Init(owner.side,owner.playerSide,owner); }
    [Rva(0xadc890)] public virtual bool Validate(Entity target) { return m_ignoreTargetSide ? _targetOptions.VerifyTargetWithoutCheckingTargetSide(target,false) : _targetOptions.VerifyTarget(target,false); }
    [Rva(0xadc6e0)] public int GetLayerMask() { return _targetOptions.GetLayerMask(); }
    [Rva(0xadc920)] public bool VerifyOnlyMotionAndCategory(Entity target) { return BattleUtil.VerifyTarget(target,_targetOptions.targetMotion,_targetOptions.targetCategory,_targetOptions.m_sourcePlayerSideMask); }
    [Rva(0xadc9b0)] public bool VerifyTargetOptionsSideType(SideType sideType) { throw new NoImpl(0xadc9b0); }
    [Rva(0xadc740)] public virtual void OnTick(FP deltaTime) { }
    [Rva(0xadca20)] public TargetValidator() { throw new NoImpl(0xadca20); }
}
