using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CDeckCardNumModify : BasicCharacterRune
{
    public int m_visitCounter;
    public int m_decreaseNum;
    [Rva(0xd9f6b0)] public override void OnInit() { throw new NoImpl(0xd9f6b0); }
    [Rva(0xd9f630)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9f630); }
    [Rva(0xd9f7c0)] public CDeckCardNumModify() { }
}
