using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EmptyActiveAbility : EmptyAbility
{
    public override Category category
    {
        [Rva(0x612fc0)] get { throw new NoImpl(0x612fc0); }
    }
    [Rva(0x612f60)] public EmptyActiveAbility() { throw new NoImpl(0x612f60); }
}
