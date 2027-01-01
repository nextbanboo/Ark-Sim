using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public static partial class Debugger
{
    public static partial class Sequence
    {
        [Rva(0x451c4f0)] [Visual] public static void LogAddToNullSequence() { }
        [Rva(0x451c470)] [Visual] public static void LogAddToInactiveSequence() { }
        [Rva(0x451c4b0)] [Visual] public static void LogAddToLockedSequence() { }
        [Rva(0x451c430)] [Visual] public static void LogAddNullTween() { }
        [Rva(0x451c3f0)] [Visual] public static void LogAddInactiveTween(Tween t) { }
        [Rva(0x451c3b0)] [Visual] public static void LogAddAlreadySequencedTween(Tween t) { }
    }
}
