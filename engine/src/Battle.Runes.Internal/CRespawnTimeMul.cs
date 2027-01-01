using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class CRespawnTimeMul : BasicCharacterRune
{
    public override int priorityQueue { [Rva(0xda0130)] get { throw new NoImpl(0xda0130); } }
    [Rva(0xd9ff60)] public override void DoPreprocessChar(ref Rune.CharacterInOut inOut, Torappu.Battle.Character character) { throw new NoImpl(0xd9ff60); }
    [Rva(0xda00d0)] public CRespawnTimeMul() { }
}
