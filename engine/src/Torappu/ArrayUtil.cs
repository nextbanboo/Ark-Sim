using System;
using System.Collections.Generic;

namespace Torappu;

public static partial class ArrayUtil
{
    public static bool Same<T>(List<T> a, List<T> b) { return Same(a, b, static (x, y) => EqualityComparer<T>.Default.Equals(x, y)); }
    public static bool Same<T>(List<T> a, List<T> b, Func<T, T, bool> comparer)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a == null || b == null || a.Count != b.Count) return false;
        for (int i = 0, n = a.Count; i < n; i++) if (!comparer(a[i], b[i])) return false;
        return true;
    }
}
