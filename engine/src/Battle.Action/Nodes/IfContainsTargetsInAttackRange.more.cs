using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle.Action;

// Nested class added in the second skeleton revision

partial class Nodes
{
    partial class IfContainsTargetsInAttackRange
    {
        public sealed partial class __c__DisplayClass4_0
        {
            public Unit source;

            [Rva(0x52acc0)] public __c__DisplayClass4_0() { }
            [Rva(0x11049e0)] public bool _Execute_b__0(Entity entity) { return source==null||source.mapLayer==entity.mapLayer; }
        }
    }
}
