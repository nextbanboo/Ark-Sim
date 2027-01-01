using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BossHudTrap : Trap, IUseGiantBossInfoPanel, IPtrObject
{
    public bool _useNormalHud;
    public Vector3 _hudOffset;
    public Vector3 _hudScale;
    public Vector2 _avatarOffset;
    public Vector2 _avatarSize;
    public bool _hideAvatarBackground;
    public bool _enableSpSliderWarning;
    public float _hudDelayToAppear;
    public bool _hideHpSlider;
    public bool _hideSpSlider;
    public BattleUIConst.GiantBossInfoType _giantBossInfoType;

    public Vector2 bossHudOffset
    {
        [Rva(0xab6c40)] get { throw new NoImpl(0xab6c40); }
    }
    public Vector3 bossHudScale
    {
        [Rva(0xab6cb0)] get { throw new NoImpl(0xab6cb0); }
    }
    public Vector2 bossAvatarOffset
    {
        [Rva(0xab6b60)] get { return _avatarOffset; }
    }
    public Vector2 bossAvatarSize
    {
        [Rva(0xab6bd0)] get { return _avatarSize; }
    }
    public bool hideAvatarBackground
    {
        [Rva(0xab6e50)] get { return _hideAvatarBackground; }
    }
    public bool enableSpSliderWarning
    {
        [Rva(0xab6d90)] get { return _enableSpSliderWarning; }
    }
    public bool lockHudPosition
    {
        [Rva(0xab71a0)] get { return true; }
    }
    public float hudDelayToAppear
    {
        [Rva(0xab6f70)] get { return _hudDelayToAppear; }
    }
    public bool hideHpSlider
    {
        [Rva(0xab6eb0)] get { return _hideHpSlider; }
    }
    public bool hideSpSlider
    {
        [Rva(0xab6f10)] get { return _hideSpSlider; }
    }
    public BattleUIConst.GiantBossInfoType giantBossInfoType
    {
        [Rva(0xab6df0)] get { return _giantBossInfoType; }
    }
    public bool isSkillAffecting
    {
        [Rva(0xab6fd0)] get { throw new NoImpl(0xab6fd0); }
    }
    public bool isSpCostSkill
    {
        [Rva(0xab70d0)] get { throw new NoImpl(0xab70d0); }
    }
    public FP skillRemainingProgress
    {
        [Rva(0xab7200)] get { throw new NoImpl(0xab7200); }
    }
    public override bool enableNormalHud
    {
        [Rva(0xab6d30)] get { return _useNormalHud; }
    }
    public Action<Unit> actionOnTakeDamage { get; set; }
    [Rva(0xab6840)] public override void OnTakeDamage(ref Modifier modifier, bool force) { throw new NoImpl(0xab6840); }
    [Rva(0xab6780)] public override void OnBorn() { throw new NoImpl(0xab6780); }
    [Rva(0xab69c0)] public BossHudTrap() { throw new NoImpl(0xab69c0); }
}
