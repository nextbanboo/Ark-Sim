using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class FilterBuffToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public const int TOGGLE_CHECKER_TICK = 10;
    public bool _excludeBuff;
    public string _buffKey;
    public PeriodicTicker m_checkerTicker;

    [Rva(0xff0fc0)] public override bool CheckInitialToggled() { return _CheckCondition(); }
    [Rva(0xff1020)] public override void LoadData(Blackboard blackboard) { }
    [Rva(0xff1080)] public override void OnAttached() { m_checkerTicker.m_tickCount=0; }
    [Rva(0xff1130)] public override void OnTick(FP deltaTime) { if(!m_checkerTicker.Tick())return;m_checkerTicker.Next();toggled=_CheckCondition(); }
    [Rva(0xff11e0)] public bool _CheckCondition() { if (owner.alive && _excludeBuff) return !owner.buffContainer.ContainsBuff(_buffKey); foreach (var p in owner.buffContainer.m_buffs) { var b = p.Lock(); if (b != null && string.Equals(b.key, _buffKey) && b.isEnabled) return true; } return false; }
    [Rva(0xff1300)] public FilterBuffToggleChecker() { throw new NoImpl(0xff1300); }
}
