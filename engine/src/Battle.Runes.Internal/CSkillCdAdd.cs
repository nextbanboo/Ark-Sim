using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSkillCdAdd : BasicCharacterRune
{
    [Rva(0xda0540)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0540); }
    [Rva(0xda06d0)] public CSkillCdAdd() { }
}
