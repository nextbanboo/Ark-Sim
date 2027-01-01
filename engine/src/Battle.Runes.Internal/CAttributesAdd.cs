using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CAttributesAdd : BasicCharacterRune
{
    [Rva(0xd9e810)] public override void DoPreprocessChar(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9e810); }
    [Rva(0xd9e8a0)] public CAttributesAdd() { }
}
