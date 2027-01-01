using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hypergryph.ToolKits;

// 骨架第二版补的嵌套类

partial class GenericPool<T>
{
    public sealed partial class __c
    {
        public static GenericPool<T>.__c __9;

        static __c() { } // .cctor 0x0：静态数据从原版内存导入
        public __c() { }
        public object __cctor_b__6_0() { return new T(); }
    }
}
