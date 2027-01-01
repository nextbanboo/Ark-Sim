using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSkillBlackboardMul : BasicCharacterRune
{
    [Rva(0xda0420)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0420); }
    [Rva(0xda04e0)] public CSkillBlackboardMul() { }
}
