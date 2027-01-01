using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CSkillCdMul : BasicCharacterRune
{
    public override int priorityQueue { [Rva(0xda0920)] get { throw new NoImpl(0xda0920); } }
    [Rva(0xda0730)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xda0730); }
    [Rva(0xda08c0)] public CSkillCdMul() { }
}
