using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RallyPoint : Trap
{
    public List<string> _retainedBuffsWhenDead;
    public bool _showFullHpOnBorn;
    public bool m_isFirstReborn;

    public bool inRallyPointMode
    {
        [Rva(0xb2cbd0)] get { return m_category == EntityCategory.TRAP_OR_ITEM; }
    }
    public bool inDefaultMode
    {
        [Rva(0xb2cb70)] get { return m_category == EntityCategory.DEFAULT; }
    }
    public override EntityCategory category
    {
        [Rva(0xb2c8d0)] get { return m_category; }
    }
    public RallyPointRebornTalent rallyPointRebornTalent { get; set; }
    public FP rebornProgress
    {
        [Rva(0xb2cc90)] get { throw new NoImpl(0xb2cc90); }
    }
    public override FP hpToShow
    {
        [Rva(0xb2c930)] get { throw new NoImpl(0xb2c930); }
    }
    public override bool withdrawable
    {
        [Rva(0xb2cdd0)] get { throw new NoImpl(0xb2cdd0); }
    }
    [Rva(0xb2c1e0)] public override void OnBorn() { throw new NoImpl(0xb2c1e0); }
    [Rva(0xb2c300)] public override void SwitchCategory(EntityCategory category) { throw new NoImpl(0xb2c300); }
    [Rva(0xb2c250)] public void RecoverHpLikeReborn() { throw new NoImpl(0xb2c250); }
    [Rva(0xb2c640)] public override bool Withdraw(bool switchToDeadState, bool force, bool manual, bool logAutoWithdraw) { throw new NoImpl(0xb2c640); }
    [Rva(0xb2bf70)] public override void OnAwake() { throw new NoImpl(0xb2bf70); }
    [Rva(0xb2c870)] public RallyPoint() { throw new NoImpl(0xb2c870); }
}
