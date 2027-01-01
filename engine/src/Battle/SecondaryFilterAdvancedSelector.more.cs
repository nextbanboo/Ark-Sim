using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class SecondaryFilterAdvancedSelector
{
    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<Entity> __9__15_0;

        static __c() { } // .cctor 0xa99f70: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xa40d30)] public int _OnPostFilter_b__15_0(Entity a, Entity b) { return -a.tauntLevel.CompareTo(b.tauntLevel); }
    }
}
