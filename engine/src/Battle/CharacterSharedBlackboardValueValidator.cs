using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CharacterSharedBlackboardValueValidator : Torappu.Battle.TargetValidator
{
    public string _blackboardKey;
    public float _valueToCompare;
    public string _valueToCompareKey;
    public Torappu.CompareType _condType;
    public Torappu.FP m_valueToCompare;

    [Rva(0xab7750)] public override void SetData(Torappu.Battle.Entity owner, Torappu.Blackboard blackboard, bool ignoreTargetSide) { base.SetData(owner, blackboard, ignoreTargetSide); m_valueToCompare = (FP)(blackboard == null ? _valueToCompare : blackboard.GetFloatOrDefault(_valueToCompareKey, _valueToCompare, false)); }
    [Rva(0xab7870)] public override bool Validate(Torappu.Battle.Entity target) { if (!base.Validate(target)) return false; var c = target as Character; if (c == null || c.sharedData == null || c.sharedData.blackboard == null || string.IsNullOrEmpty(_blackboardKey)) return false; return MathUtil.CompareFP(c.sharedData.blackboard.GetFpOrDefault(_blackboardKey, (FP)0f, false), m_valueToCompare, _condType); }
    [Rva(0xab7ab0)] public CharacterSharedBlackboardValueValidator() { throw new NoImpl(0xab7ab0); }
}
