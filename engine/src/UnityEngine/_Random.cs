namespace UnityEngine;
public static partial class Random
{
    // UnityPlayer.dll 2021.3.39f1 0x79420, 0x79510, 0x79720. The state is taken from the original at the start
    public static bool _set; public static uint _x, _y, _z, _w;
    public static void _State(byte[] raw) { _set = true; _x = System.BitConverter.ToUInt32(raw, 0); _y = System.BitConverter.ToUInt32(raw, 4); _z = System.BitConverter.ToUInt32(raw, 8); _w = System.BitConverter.ToUInt32(raw, 12); }
    static uint _Next(int rva) { if (!_set) throw new NoImpl(rva); uint t = _x ^ (_x << 11); _x = _y; _y = _z; _z = _w; return _w = (((_w >> 11) ^ t) >> 8) ^ _w ^ t; }
    static float _Unit(int rva) => (_Next(rva) & 0x7fffff) * 1.1920930376163597e-07f;
    static int _Int(int a, int b) => a < b ? a + (int)(_Next(0x6ec5b70) % (uint)(b - a)) : a > b ? a - (int)(_Next(0x6ec5b70) % (uint)(a - b)) : a;
}
