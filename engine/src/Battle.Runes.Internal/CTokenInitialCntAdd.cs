using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CTokenInitialCntAdd : BasicCharacterRune
{
    [Rva(0xda0dc0)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0dc0); }
    [Rva(0xda0ea0)] public CTokenInitialCntAdd() { }
}
