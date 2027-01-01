using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class TargetTrigger : MonoBehaviour, IDrawableRange
{
    public abstract Entity target { get; }
    public Ability ability { get; set; }
    public virtual bool isReadyToTrig
    {
        [Rva(0xadc5b0)] get { return target!=null; }
    }
    public virtual TargetSelector selector
    {
        [Rva(0xad1c90)] get { return null; }
    }
    [Rva(0xad1c30)] public virtual void SetData(Blackboard blackboard) { }
    [Rva(0xadc410)] public virtual void Reset(Entity owner, Ability ability) { this.ability=ability; }
    public abstract bool Search(bool force);
    public abstract bool CheckTargetIn(ILocatable target);
    [Rva(0xadaca0)] public virtual void OnAbilityExtendUpdated(FP extend) { }
    [Rva(0xadc4f0)] public TargetTrigger() { throw new NoImpl(0xadc4f0); }
}
