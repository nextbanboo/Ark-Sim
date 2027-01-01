using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSkillBlackboardAdd : BasicCharacterRune
{
    [Rva(0xda0300)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0300); }
    [Rva(0xda03c0)] public CSkillBlackboardAdd() { }
}
