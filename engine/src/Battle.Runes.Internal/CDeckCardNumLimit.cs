using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CDeckCardNumLimit : BasicCharacterRune
{
    public int m_visitCounter;
    public int m_limitNum;
    [Rva(0xd9f460)] public override void OnInit() { throw new NoImpl(0xd9f460); }
    [Rva(0xd9f3e0)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9f3e0); }
    [Rva(0xd9f5d0)] public CDeckCardNumLimit() { }
}
