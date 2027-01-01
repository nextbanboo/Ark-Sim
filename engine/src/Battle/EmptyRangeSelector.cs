using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EmptyRangeSelector : RangeSelector
{
    public bool limitTargetNum
    {
        [Rva(0xa6f5c0)] get { return false; }
    }
    public override SideType targetSide
    {
        [Rva(0xa6f740)] get { return SideType.NONE; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa6f6e0)] get { return MotionMask.NONE; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa6f680)] get { return EntityCategory.NONE; }
    }
    public int maxTargetNum
    {
        [Rva(0xa6f620)] get { return 0; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa6f560)] get { return false; }
    }
    [Rva(0xa6f4a0)] public override void OnPostFilter(List<Entity> candidates) { }
    [Rva(0xa6f440)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa6f500)] public EmptyRangeSelector() { throw new NoImpl(0xa6f500); }
}
