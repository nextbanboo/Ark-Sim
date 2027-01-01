using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle.Action;

// Nested class added in the second skeleton revision

partial class Nodes
{
    partial class Svash2EmitProjectileFixedDirection
    {
        public sealed partial class __c__DisplayClass14_0
        {
            public Svash2EmitProjectileFixedDirection __4__this;
            public Entity selectSource;
            public TargetOptions targetOption;

            [Rva(0x52acc0)] public __c__DisplayClass14_0() { }
            [Rva(0x12806f0)] public bool __GetTargetMountPoint_b__0(Entity entity) { return __4__this._ValidateProjectileTarget(entity,selectSource,targetOption); }
        }
    }
}
