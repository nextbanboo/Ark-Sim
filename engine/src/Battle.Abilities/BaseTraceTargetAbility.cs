using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class BaseTraceTargetAbility : AbilityStandard
{
    public float _searchCoolDown;
    public bool _enableTraceTarget;
    public bool _enableForceTraceTile;
    public Vector2 _traceRandomOffset;
    public bool _forceTraceTarget;
    public Entity m_traceTarget;
    public Tile m_traceTile;
    public TracePositionCursor m_tracePositionCursor;
    public bool m_enableTraceTarget;
    public bool m_enableTraceTile;
    public bool m_enableTrace;

    public override Category category
    {
        [Rva(0x100c740)] get { throw new NoImpl(0x100c740); }
    }
    public override FP cooldown
    {
        [Rva(0x10113e0)] get { throw new NoImpl(0x10113e0); }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0x10117e0)] get { throw new NoImpl(0x10117e0); }
    }
    public override SelectTargetTiming selectTargetTiming
    {
        [Rva(0x1011840)] get { throw new NoImpl(0x1011840); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0x1011380)] get { return false; }
    }
    public override bool allowNoTarget
    {
        [Rva(0x1011320)] get { return false; }
    }
    public Enemy ownerE
    {
        [Rva(0x10116f0)] get { throw new NoImpl(0x10116f0); }
    }
    public virtual bool usingTraceCursor
    {
        [Rva(0x1011af0)] get { throw new NoImpl(0x1011af0); }
    }
    public virtual Tile traceTile
    {
        [Rva(0x1011a90)] get { return m_traceTile; }
    }
    public virtual Entity traceTarget
    {
        [Rva(0x1011a30)] get { return m_traceTarget; }
        [Rva(0x1011bb0)] set { m_traceTarget = value; }
    }
    public virtual TracePositionCursor tracePositionCursor
    {
        [Rva(0x10118a0)] get { throw new NoImpl(0x10118a0); }
    }
    public virtual bool hasTraceTarget
    {
        [Rva(0x10115e0)] get { throw new NoImpl(0x10115e0); }
    }
    public bool enableTrace
    {
        [Rva(0x1011580)] get { return m_enableTrace; }
    }
    public virtual bool enableTraceTarget
    {
        [Rva(0x1011520)] get { return false; }
    }
    public virtual bool enableForceTraceTile
    {
        [Rva(0x1011470)] get { throw new NoImpl(0x1011470); }
    }
    [Rva(0x1010a30)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0x1010960)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0x10109c0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0x1010a90)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0x1010d50)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0x1010d50); }
    [Rva(0x1010cc0)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0x1010cc0); }
    [Rva(0x1010bb0)] public override void OnAttached() { throw new NoImpl(0x1010bb0); }
    [Rva(0x1010c40)] public override void OnDetached() { throw new NoImpl(0x1010c40); }
    [Rva(0x1010850)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0x1010850); }
    [Rva(0x1010b20)] public virtual void MarkTraceReached() { throw new NoImpl(0x1010b20); }
    [Rva(0x100c6d0)] public virtual void SetEnableTrace(bool enable) { throw new NoImpl(0x100c6d0); }
    [Rva(0x1011150)] public virtual Entity SearchTraceTarget() { return null; }
    [Rva(0x10111b0)] public void SetEnableTraceTarget(bool isEnable) { m_enableTraceTarget = isEnable; }
    [Rva(0x1011220)] public void SetEnableTraceTile(bool isEnable) { m_enableTraceTile = isEnable; }
    [Rva(0x1010de0)] public bool RegisterTraceTile(Tile tile) { throw new NoImpl(0x1010de0); }
    [Rva(0x1011290)] public BaseTraceTargetAbility() { throw new NoImpl(0x1011290); }
}
