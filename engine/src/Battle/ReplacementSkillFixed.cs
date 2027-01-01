using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ReplacementSkillFixed : ReplacementSkill
{
    public bool _allowReplacementOnTick;

    public override ReplacementOnTickMode replacementOnTickMode
    {
        [Rva(0x9ed7f0)] get { return (ReplacementOnTickMode)(_allowReplacementOnTick?2:1); }
    }
    [Rva(0x9ed490)] public override bool CanPreRegisterReplacementOnTick() { throw new NoImpl(0x9ed490); }
    [Rva(0x9ed700)] public ReplacementSkillFixed() { throw new NoImpl(0x9ed700); }
}
