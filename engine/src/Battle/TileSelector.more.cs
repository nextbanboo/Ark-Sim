using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class TileSelector
{
    public sealed partial class __c__DisplayClass92_0
    {
        public Vector2 characterPos;

        [Rva(0x52acc0)] public __c__DisplayClass92_0() { }
        [Rva(0xab0190)] public int __DoFilter_b__0(Tile a, Tile b) { throw new NoImpl(0xab0190); }
    }

    public sealed partial class __c__DisplayClass92_1
    {
        public Vector2 characterPos;

        [Rva(0x52acc0)] public __c__DisplayClass92_1() { }
        [Rva(0xab0190)] public int __DoFilter_b__1(Tile a, Tile b) { throw new NoImpl(0xab0190); }
    }

    public sealed partial class __c__DisplayClass92_2
    {
        public Entity target;
        public Enemy enemy;
        public Comparison<Tile> __9__3;

        [Rva(0x52acc0)] public __c__DisplayClass92_2() { }
        [Rva(0xab0270)] public int __DoFilter_b__2(Tile A, Tile B) { return (A.mapPosition-target.mapPosition).sqrMagnitude.CompareTo((B.mapPosition-target.mapPosition).sqrMagnitude); }
        [Rva(0xab0350)] public int __DoFilter_b__3(Tile A, Tile B) { return (A.mapPosition-enemy.mapPosition).sqrMagnitude.CompareTo((B.mapPosition-enemy.mapPosition).sqrMagnitude); }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<Tile> __9__92_4;

        static __c() { } // .cctor 0xab04b0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xaafd30)] public int __DoFilter_b__92_4(Tile a, Tile b) { var x=a.GetCharacter();var y=b.GetCharacter();if(x==null)return -1;if(y==null)return 1;return (int)((x.createdTime-y.createdTime)._serializedValue>>32); }
    }

    public sealed partial class __c__DisplayClass114_0
    {
        public Vector2 mapCenterPos;

        [Rva(0x52acc0)] public __c__DisplayClass114_0() { }
        [Rva(0xaafec0)] public int __SortTiles_DistToMapCenterDes_b__0(Tile tileX, Tile tileY) { throw new NoImpl(0xaafec0); }
    }
}
