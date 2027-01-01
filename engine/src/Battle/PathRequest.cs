using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct PathRequest : IEquatable<PathRequest>
{
    public GridPosition targetPos;
    public MotionMode motionMode;
    public bool allowDiagonalMove;
    public PathCostProfile costProfile;

    [Rva(0x90e6d0)] public bool Equals(PathRequest other) { return allowDiagonalMove==other.allowDiagonalMove && motionMode==other.motionMode && costProfile==other.costProfile && targetPos.row==other.targetPos.row && targetPos.col==other.targetPos.col; }
    [Rva(0x90e720)] public override bool Equals(object obj) { throw new NoImpl(0x90e720); }
    [Rva(0x90e7e0)] public override int GetHashCode() { return unchecked((((targetPos.GetHashCode()*4 | (int)motionMode)*2 | (allowDiagonalMove ? 1:0))*0x18d) ^ (int)costProfile); }
}
