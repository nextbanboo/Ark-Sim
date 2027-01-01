using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BlockedBaseSelector : AdvancedSelector
{
    [Rva(0xa38c80)] public override bool ValidateTarget(Entity target) { return base.ValidateTarget(target) && ValidateTargetFree(target,m_targetOptions.ignoreTargetFree,onlyIgnoreSomeOfTargetFreeCase,abnormalFlag,abnormalCombo); }
    [Rva(0xa38ba0)] public static bool ValidateTargetFree(Entity target, bool ignoreTargetFree, bool onlyIgnoreSomeOfTargetFreeCase, AbnormalFlag abnormalFlag, AbnormalCombo abnormalCombo) { if(!ignoreTargetFree) return !target.isInvincible;return !onlyIgnoreSomeOfTargetFreeCase || !target.IsStillTargetFreeWithImmuneFlag(abnormalFlag,abnormalCombo); }
    [Rva(0xa38dd0)] public BlockedBaseSelector() { throw new NoImpl(0xa38dd0); }
}
