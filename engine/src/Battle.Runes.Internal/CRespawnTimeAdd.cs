using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CRespawnTimeAdd : BasicCharacterRune
{
    [Rva(0xd9fd90)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9fd90); }
    [Rva(0xd9ff00)] public CRespawnTimeAdd() { }
}
