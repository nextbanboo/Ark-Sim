using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CAttributesAdditiveMul : BasicCharacterRune
{
    [Rva(0xd9e900)] public override void DoPreprocessChar(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9e900); }
    [Rva(0xd9e990)] public CAttributesAdditiveMul() { }
}
