using System;

namespace UnityEngine;

/// <summary>Single-precision asinf and acosf as statically linked into the two original dlls. They are not correctly rounded, so MathF would differ in the last bit.
/// UnityPlayer.dll uses the version without FMA; GameAssembly.dll uses the FMA one on CPUs that support it</summary>
internal static class _Crt
{
    static float U(float r, bool fma)
    {
        if (fma) { float a = MathF.FusedMultiplyAdd(-r, 0.003961374517530203f, -0.013381929136812687f); a = MathF.FusedMultiplyAdd(r, a, -0.05652986839413643f); a = MathF.FusedMultiplyAdd(r, a, 0.18416160345077515f); return a * r / MathF.FusedMultiplyAdd(-r, 0.8364112973213196f, 1.1049696207046509f); }
        return (((-0.013381929136812687f - r * 0.003961374517530203f) * r - 0.05652986839413643f) * r + 0.18416160345077515f) * r / (1.1049696207046509f - r * 0.8364112973213196f);
    }
    static float High(float s) => BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(s) & unchecked((int)0xffff0000));
    public static float Acosf(float x, bool fma)
    {
        float y = MathF.Abs(x); if (float.IsNaN(x) || y > 1f) return float.NaN; if (y < 1.4901161E-08f) return 1.5707964f; if (x == 1f) return 0f; if (x == -1f) return 3.1415927f;
        bool big = y >= 0.5f; float r = big ? (1f - y) * 0.5f : y * y, s = big ? MathF.Sqrt(r) : 0f, u = U(r, fma);
        if (!big) return (float)(1.5707963267948966 - ((double)x - (6.123233995736766E-17 - (double)(u * x))));
        if (x < 0f) { double t = (double)(u * s) - 6.123233995736766E-17 + (double)s; return (float)(3.141592653589793 - (t + t)); }
        float h = High(s), c = (fma ? MathF.FusedMultiplyAdd(-h, h, r) : r - h * h) / (h + s); c += c;
        return (fma ? MathF.FusedMultiplyAdd(u, s + s, c) : (s + s) * u + c) + (h + h);
    }
    public static float Asinf(float x)
    {
        float y = MathF.Abs(x); if (float.IsNaN(x) || y > 1f) return float.NaN; if (y < 6.1035156E-05f) return x; if (y == 1f) return x * 1.5707964f;
        bool big = y >= 0.5f; float r = big ? (1f - y) * 0.5f : y * y, s = big ? MathF.Sqrt(r) : 0f, u = U(r, false), v;
        if (big) { float h = High(s), c = (r - h * h) / (h + s); v = 0.7853981256484985f - (s * 2f * u - (7.549789415861596E-08f - (c + c)) - (0.7853981256484985f - h * 2f)); } else v = u * y + y;
        return x < 0f ? -v : v;
    }
    // sinf, cosf: reduce |x| to within 45 degrees, double-precision polynomial, one final rounding (UnityPlayer.dll 0x1677040, 0x1675bb0, the FMA branch)
    static double SinPoly(double x) { double q = x * x, p = Math.FusedMultiplyAdd(q, 2.7557319223985893E-06, -0.0001984126984126984); p = Math.FusedMultiplyAdd(q, p, 0.008333333333333333); p = Math.FusedMultiplyAdd(q, p, -0.16666666666666666); return Math.FusedMultiplyAdd(p, x * q, x); }
    static double CosPoly(double x) { double q = x * x, p = Math.FusedMultiplyAdd(q, -2.755731922398589E-07, 2.4801587301587298E-05); p = Math.FusedMultiplyAdd(q, p, -0.0013888888888888887); p = Math.FusedMultiplyAdd(q, p, 0.041666666666666664); return Math.FusedMultiplyAdd(p, q * q, 1.0 - q * 0.5); }
    static int Fold(ref double y) { int n = (int)Math.FusedMultiplyAdd(0.6366197723675814, y, 0.5); y = Math.FusedMultiplyAdd(-n, 1.5707963267341256, y) - n * 6.077100506506192E-11; return n; }
    public static float Sinf(float x)
    {
        double y = Math.Abs((double)x); if (y < 0.0001220703125) return x; if (y < 0.0078125) return (float)Math.FusedMultiplyAdd(-((double)x * x * x), 0.16666666666666666, x);
        if (y <= 0.7853981633974483) return (float)SinPoly(x); if (!(y < 16779436.0)) return (float)Math.Sin(x);
        int n = Fold(ref y); double r = (n & 1) == 0 ? SinPoly(y) : CosPoly(y); return (float)((n & 2) != 0 != x < 0f ? -r : r);
    }
    public static float Cosf(float x)
    {
        double y = Math.Abs((double)x); if (y < 0.0001220703125) return 1f; if (y < 0.0078125) return (float)Math.FusedMultiplyAdd(-(y * 0.5), y, 1.0);
        if (y <= 0.7853981633974483) return (float)CosPoly(y); if (!(y < 16779436.0)) return (float)Math.Cos(x);
        int n = Fold(ref y); double r = (n & 1) == 0 ? CosPoly(y) : SinPoly(y); return (float)((n + 1 & 2) != 0 ? -r : r);
    }
    /// <summary>atan2f computes in double precision internally and then rounds, as in the original</summary>
    public static float Atan2f(float y, float x) => (float)Math.Atan2(y, x);
}
