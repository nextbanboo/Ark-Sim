using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CBlockCntMax : BasicCharacterRune
{
    [Rva(0xd9ed60)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9ed60); }
    [Rva(0xd9eee0)] public CBlockCntMax() { }
}
