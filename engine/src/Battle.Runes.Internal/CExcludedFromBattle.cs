using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CExcludedFromBattle : BasicCharacterRune
{
    [Rva(0xd9fa70)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9fa70); }
    [Rva(0xd9fb60)] public CExcludedFromBattle() { }
}
