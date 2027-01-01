using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class SpineAnimator
{
    public sealed partial class __c__DisplayClass74_0
    {
        public SpineAnimator __4__this;
        public Color baseColor;

        [Rva(0x52acc0)] public __c__DisplayClass74_0() { }
        [Rva(0x64e260)] public void _OnTakeDamage_b__1(float val) { throw new NoImpl(0x64e260); }
        [Rva(0x64e360)] public void _OnTakeDamage_b__2() { throw new NoImpl(0x64e360); }
    }

    public sealed partial class __c__DisplayClass88_0
    {
        public bool enable;

        [Rva(0x52acc0)] public __c__DisplayClass88_0() { }
        [Rva(0x64e3e0)] public void _EnableSkeletonManualUpdate_b__0(Spine.Unity.SkeletonAnimation skeleton)
        {
            _SetSkeletonManualUpdate(skeleton, enable);
        }
    }
}
