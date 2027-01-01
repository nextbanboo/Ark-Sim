using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CBlockCntAdd : BasicCharacterRune
{
    [Rva(0xd9eba0)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9eba0); }
    [Rva(0xd9ed00)] public CBlockCntAdd() { }
}
