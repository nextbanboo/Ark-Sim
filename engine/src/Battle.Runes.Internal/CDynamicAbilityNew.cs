using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CDynamicAbilityNew : BasicCharacterRune
{
    [Rva(0xd9f820)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9f820); }
    [Rva(0xd9fa10)] public CDynamicAbilityNew() { }
}
