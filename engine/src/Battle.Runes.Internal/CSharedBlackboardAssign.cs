using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSharedBlackboardAssign : BasicCharacterRune
{
    [Rva(0xda0190)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0190); }
    [Rva(0xda02a0)] public CSharedBlackboardAssign() { }
}
