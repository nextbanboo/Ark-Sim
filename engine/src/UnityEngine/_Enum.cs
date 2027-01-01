using System.Runtime.CompilerServices;
namespace UnityEngine;
/// <summary>Enum to integer without boxing</summary>
public static class _Enum
{
    static class Of<T> { public static readonly bool Plain = typeof(T).IsEnum && System.Enum.GetUnderlyingType(typeof(T)) == typeof(int); }
    public static int Int<T>(T v) => Of<T>.Plain ? Unsafe.As<T, int>(ref v) : System.Convert.ToInt32(v);
}
