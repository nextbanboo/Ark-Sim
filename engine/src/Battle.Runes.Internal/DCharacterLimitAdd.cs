using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class DCharacterLimitAdd : BasicDeckRune
{
    [Rva(0xdb7f90)] public DCharacterLimitAdd() { }
    [Rva(0xdb7e10)] public override void PreprocessDeckData(Torappu.Battle.Deck deck) { throw new NoImpl(0xdb7e10); }
}
