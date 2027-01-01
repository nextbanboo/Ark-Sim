using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class SharedUtils
{
    [Rva(0x21571e0)] public static bool HasEvolveOne(RarityRank rarity) { throw new NoImpl(0x21571e0); }
    [Rva(0x21571f0)] public static bool HasEvolveTwo(RarityRank rarity) { throw new NoImpl(0x21571f0); }
    [Rva(0x2157200)] public static FP ProcessFinalScaler(FP value) { return value>=(FP)0 ? value : (FP)1+value; }
}
