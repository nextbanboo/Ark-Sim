using Torappu.Battle;
namespace UnityEngine;
/// <summary>World position of the tile centre. Tiles hardly ever move; recompute only when one does</summary>
public static class _Spots
{
    static Map of; static int ver = -1, high, wide; static Vector2[] at = new Vector2[0]; static bool[] on = new bool[0];
    public static Vector2[] Of(Map m, int h, int w)
    {
        if (ReferenceEquals(of, m) && ver == _World2D.Spots && high == h && wide == w) return at; if (at.Length < h * w) at = new Vector2[h * w];
        for (int r = 0; r < h; r++) for (int c = 0; c < w; c++) { var t = m[r, c]; _World2D.Spot(t._go._transform); at[r * w + c] = t.worldPosition; } of = m; high = h; wide = w; ver = _World2D.Spots; return at;
    }
    /// <summary>Which tile centres are covered by these colliders</summary>
    public static bool[] Covered(Collider2D[] l, Vector2[] p, int n) { if (on.Length < n) on = new bool[n]; else System.Array.Clear(on, 0, n); for (int i = 0; i < l.Length; i++) l[i]._Seen()?.Mark(p, on, n); return on; }
}
