using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct GridPosition : IComparable<GridPosition>, IEquatable<GridPosition>
{
    public static GridPosition GRID_ZERO;
    public static GridPosition GRID_LEFT;
    public static GridPosition GRID_RIGHT;
    public static GridPosition GRID_UP;
    public static GridPosition GRID_DOWN;
    public static GridPosition GRID_UP_LEFT;
    public static GridPosition GRID_UP_RIGHT;
    public static GridPosition GRID_DOWN_LEFT;
    public static GridPosition GRID_DOWN_RIGHT;
    public static GridPosition GRID_DISABLE_DUMMY;
    public static GridPosition[] GRID_FOUR_WAYS;
    public static GridPosition[] GRID_EIGHT_WAYS;
    public static GridPosition ZERO;
    public static GridPosition ONE;
    public static GridPosition NEGATIVE_ONE;
    public int row;
    public int col;

    public int manhattan
    {
        [Rva(0x214ec10)] get { return unchecked((row<0 ? -row : row) + (col<0 ? -col : col)); }
    }
    public float magnitude
    {
        [Rva(0x214ebe0)] get { throw new NoImpl(0x214ebe0); }
    }
    public int sqrMagnitude
    {
        [Rva(0x214ec70)] get { throw new NoImpl(0x214ec70); }
    }
    public Vector2 asLocalPosition
    {
        [Rva(0x214ebc0)] get { return new Vector2(col,row); }
    }
    [Rva(0x533de0)] public GridPosition(int row, int col) : this() { this.row=row; this.col=col; }
    [Rva(0x214e720)] public override string ToString() { throw new NoImpl(0x214e720); }
    [Rva(0x214e400)] public override bool Equals(object obj) { throw new NoImpl(0x214e400); }
    [Rva(0x214e330)] public int CompareTo(GridPosition other) { throw new NoImpl(0x214e330); }
    [Rva(0x214e4f0)] public override int GetHashCode() { return unchecked((row << 16) + col); }
    [Rva(0x214e3b0)] public static int Encode(GridPosition position) { throw new NoImpl(0x214e3b0); }
    [Rva(0x214e370)] public static GridPosition Decode(int hashCode) { throw new NoImpl(0x214e370); }
    [Rva(0x214e4b0)] public static GridPosition FromVectorPosition(Vector2 vec) { return new GridPosition(unchecked((int)Math.Round(vec.y, MidpointRounding.ToEven)), unchecked((int)Math.Round(vec.x, MidpointRounding.ToEven))); }
    [Rva(0x214ee00)] public static GridPosition operator -(GridPosition pos) { throw new NoImpl(0x214ee00); }
    [Rva(0x214ec80)] public static GridPosition operator +(GridPosition lhs, GridPosition rhs) { return new GridPosition(lhs.row+rhs.row,lhs.col+rhs.col); }
    [Rva(0x214ede0)] public static GridPosition operator -(GridPosition lhs, GridPosition rhs) { return new GridPosition(lhs.row-rhs.row,lhs.col-rhs.col); }
    [Rva(0x214eca0)] public static bool operator ==(GridPosition lhs, GridPosition rhs) { return lhs.row==rhs.row && lhs.col==rhs.col; }
    [Rva(0x214ecc0)] public static bool operator !=(GridPosition lhs, GridPosition rhs) { return !(lhs==rhs); }
    [Rva(0x214ed90)] public static Vector2 operator *(GridPosition lhs, Vector2 rhs) { throw new NoImpl(0x214ed90); }
    [Rva(0x214ed40)] public static Vector2 operator *(Vector2 lhs, GridPosition rhs) { throw new NoImpl(0x214ed40); }
    [Rva(0x214ed70)] public static GridPosition operator *(GridPosition lhs, int rhs) { throw new NoImpl(0x214ed70); }
    [Rva(0x214edc0)] public static GridPosition operator *(int lhs, GridPosition rhs) { throw new NoImpl(0x214edc0); }
    [Rva(0x214e350)] public static int Cross(GridPosition lhs, GridPosition rhs) { return unchecked(lhs.row * rhs.col - lhs.col * rhs.row); }
    [Rva(0x214e390)] public static int Dot(GridPosition lhs, GridPosition rhs) { return unchecked(lhs.col * rhs.col + lhs.row * rhs.row); }
    [Rva(0x214e590)] public static bool IsAdjacent(GridPosition lhs, GridPosition rhs) { throw new NoImpl(0x214e590); }
    [Rva(0x214e500)] public static bool IsAdjacent8Dirs(GridPosition lhs, GridPosition rhs) { throw new NoImpl(0x214e500); }
    [Rva(0x214e640)] public static GridPosition RotateVector(GridPosition pos, SharedConsts.Direction current, SharedConsts.Direction target) { switch (unchecked((int)target - (int)current + 4) % 4) { case 0: return pos; case 1: return new GridPosition(-pos.col, pos.row); case 2: return new GridPosition(-pos.row, -pos.col); case 3: return new GridPosition(pos.col, -pos.row); default: throw new NotImplementedException(); } }
    [Rva(0x10077e0)] public bool Equals(GridPosition other) { return row==other.row && col==other.col; }
    static GridPosition() { } // .cctor 0x214e7b0: static data is imported from original memory
}
