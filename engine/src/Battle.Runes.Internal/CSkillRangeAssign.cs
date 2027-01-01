using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSkillRangeAssign : BasicCharacterRune
{
    [Rva(0xda0980)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0980); }
    [Rva(0xda0af0)] public CSkillRangeAssign() { }
}
