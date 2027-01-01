using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class RandomFactory
{
    [Rva(0x6a94680)] public static System.Random Create(AlgorithmType algorithm) { throw new NoImpl(0x6a94680); }
    [Rva(0x6a948b0)] public static System.Random Create(int seed, AlgorithmType algorithm) { throw new NoImpl(0x6a948b0); }

    public enum AlgorithmType
    {
        DEFAULT = 0,
        LCG = 1,
        MERSENNE_TWISTER = 2,
        MOTHER_OF_ALL = 3,
        RANROT_B = 4,
        SFMT = 5,
        WELL = 6,
        XORSHIFT = 7,
    }
}
