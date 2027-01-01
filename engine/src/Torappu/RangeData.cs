using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RangeData
{
    public const SharedConsts.Direction RANGE_STANDARD_DIRECTION = (SharedConsts.Direction)(0);
    public static List<GridPosition> s_sharedList;
    public static HashSet<GridPosition> s_sharedRemainingSet;
    public static HashSet<GridPosition> s_sharedAllSet;
    public string id;
    public SharedConsts.Direction direction;
    public List<GridPosition> grids;

    [Rva(0x2473c50)] public void OnInit() { throw new NoImpl(0x2473c50); }
    [Rva(0x2473c50)] public void _ConstructBoundingBoxes() { throw new NoImpl(0x2473c50); }
    [Rva(0x24741b0)] public RangeData() { direction=(SharedConsts.Direction)1;grids=new List<GridPosition>(); }
    static RangeData() { } // .cctor 0x2474060: static data is imported from original memory

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<GridPosition> __9__9_0;

        static __c() { } // .cctor 0x247ccb0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x247c750)] public int _ConstructBoundingBoxes_b__9_0(GridPosition lhs, GridPosition rhs) { return lhs.row==rhs.row ? unchecked(lhs.col-rhs.col) : unchecked(lhs.row-rhs.row); }
    }
}
