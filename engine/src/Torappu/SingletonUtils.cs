using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class SingletonUtils
{
    [Rva(0x6a4a690)] public static void CheckConstructor(Type t) { /* 原版检查“不许有公开构造函数”，骨架里构造函数一律公开，不查 */ }
}
