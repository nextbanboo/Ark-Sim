using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CTalentBlackbAssign : BasicCharacterRune
{
    [Rva(0xda0b50)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0b50); }
    [Rva(0xda0d60)] public CTalentBlackbAssign() { }
}
