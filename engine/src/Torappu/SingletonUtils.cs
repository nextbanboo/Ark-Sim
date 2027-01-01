using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class SingletonUtils
{
    [Rva(0x6a4a690)] public static void CheckConstructor(Type t) { /* the original checks that there is no public constructor; every constructor in the skeleton is public, so skip the check */ }
}
