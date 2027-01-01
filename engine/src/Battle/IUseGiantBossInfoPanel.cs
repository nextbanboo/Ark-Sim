using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IUseGiantBossInfoPanel : IPtrObject
{
    Vector2 bossHudOffset { get; }
    Vector3 bossHudScale { get; }
    Vector2 bossAvatarOffset { get; }
    Vector2 bossAvatarSize { get; }
    bool hideAvatarBackground { get; }
    bool enableSpSliderWarning { get; }
    bool lockHudPosition { get; }
    float hudDelayToAppear { get; }
    bool hideHpSlider { get; }
    bool hideSpSlider { get; }
    BattleUIConst.GiantBossInfoType giantBossInfoType { get; }
    Transform uiPoint { get; }
    string id { get; }
    Action<Unit> actionOnTakeDamage { get; set; }
    FP hpToShow { get; }
    FP maxHp { get; }
    FP esToShow { get; }
    FP maxEs { get; }
    bool alive { get; }
    Entity.SpController spController { get; }
    FP skillRemainingProgress { get; }
    bool isSkillAffecting { get; }
    bool isSpCostSkill { get; }
    bool epIsFull { get; }
    ElementType minEpTypeToShow { get; }
    FP[] epArrayToShow { get; }
    Entity.EPController epController { get; }
    FP maxEp { get; }
    bool isInEpBreakRecovery { get; }
}
