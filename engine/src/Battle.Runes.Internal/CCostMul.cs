using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CCostMul : BasicCharacterRune
{
    public override int priorityQueue { [Rva(0xd9f380)] get { throw new NoImpl(0xd9f380); } }
    [Rva(0xd9f160)] public override void DoPreprocessChar(ref CharacterInOut inOut, Character character) { throw new NoImpl(0xd9f160); }
    [Rva(0xd9f320)] public CCostMul() { }
}
