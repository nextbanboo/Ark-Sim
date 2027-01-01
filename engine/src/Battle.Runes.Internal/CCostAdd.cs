using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CCostAdd : BasicCharacterRune
{
    [Rva(0xd9ef40)] public override void DoPreprocessChar(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9ef40); }
    [Rva(0xd9f100)] public CCostAdd() { }
}
