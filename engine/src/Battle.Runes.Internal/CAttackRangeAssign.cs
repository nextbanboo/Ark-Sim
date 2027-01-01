using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CAttackRangeAssign : BasicCharacterRune
{
    [Rva(0xd9e050)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9e050); }
    [Rva(0xd9e7b0)] public CAttackRangeAssign() { }
}
