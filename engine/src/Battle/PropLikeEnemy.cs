using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class PropLikeEnemy : Enemy
{
    public bool _acceptSpecificDamageType;
    public DamageType _acceptDamageType;
    public List<string> _basicEffects;
    public bool _onlyAffectSpecificModeIndex;
    public int _specificModeIndex;
    public bool _hasSp;

    [Rva(0xb29570)] public override bool DoApplyModifier(ref Modifier modifier, bool force)
    {
        if (!CheckIsInPropLikeState()) return base.DoApplyModifier(ref modifier, force);
        switch ((int)modifier.targetType)
        {
            case 0:
                if (_acceptSpecificDamageType && (int)modifier.damageType != 3 && _acceptDamageType != modifier.damageType) return false;
                if (modifier.finalDelta < (FP)0) { hp = hp - (FP)1; modifier.realDelta = (FP)(-1); }
                return true;
            case 1:
            {
                if (!_hasSp || !force && spModifyStopped) return false;
                FP prev = sp;
                if (force || !spRecoverStopped || modifier.finalDelta < (FP)0) sp = sp + modifier.finalDelta;
                modifier.realDelta = sp - prev;
                return true;
            }
            default: return base.DoApplyModifier(ref modifier, force);
        }
    }
    [Rva(0xb29a90)] public override void OnBorn() { base.OnBorn(); BattleController.instance.CreateEffects(_basicEffects, this, this); }
    [Rva(0xb29910)] public override void GatherEffects(List<string> effects) { base.GatherEffects(effects); foreach (var e in _basicEffects) if (!string.IsNullOrEmpty(e)) effects.Add(e); }
    [Rva(0xb294e0)] public bool CheckIsInPropLikeState() { return !_onlyAffectSpecificModeIndex || currentMode.index == _specificModeIndex; }
    [Rva(0xb29b40)] public PropLikeEnemy() { throw new NoImpl(0xb29b40); }
}
