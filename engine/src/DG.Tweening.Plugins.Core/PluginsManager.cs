using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core;

/// <summary>Written from machine code at 0x48324e0. The four common plugins are in the skeleton; any other throws NoImpl when reached rather than being replaced by something else</summary>
public static partial class PluginsManager
{
    public static ITweenPlugin _floatPlugin;
    public static ITweenPlugin _doublePlugin;
    public static ITweenPlugin _intPlugin;
    public static ITweenPlugin _uintPlugin;
    public static ITweenPlugin _longPlugin;
    public static ITweenPlugin _ulongPlugin;
    public static ITweenPlugin _vector2Plugin;
    public static ITweenPlugin _vector3Plugin;
    public static ITweenPlugin _vector4Plugin;
    public static ITweenPlugin _quaternionPlugin;
    public static ITweenPlugin _colorPlugin;
    public static ITweenPlugin _rectPlugin;
    public static ITweenPlugin _rectOffsetPlugin;
    public static ITweenPlugin _stringPlugin;
    public static ITweenPlugin _vector3ArrayPlugin;
    public static ITweenPlugin _color2Plugin;
    public const int _MaxCustomPlugins = 20;
    public static Dictionary<Type, ITweenPlugin> _customPlugins;

    public static ABSTweenPlugin<T1, T2, TPlugOptions> GetDefaultPlugin<T1, T2, TPlugOptions>() where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        Type t1 = typeof(T1), t2 = typeof(T2); ITweenPlugin plugin = null;
        if (t1 == typeof(Vector3) && t1 == t2) plugin = _vector3Plugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(Vector3) && t2 == typeof(Vector3[])) plugin = _vector3ArrayPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(Quaternion)) { if (t2 == typeof(Quaternion)) DG.Tweening.Core.Debugger.LogError("Quaternion tweens require a Vector3 endValue", null); else plugin = _quaternionPlugin ??= new QuaternionPlugin(); }
        else if (t1 == typeof(Vector2)) plugin = _vector2Plugin ??= new Vector2Plugin();
        else if (t1 == typeof(float)) plugin = _floatPlugin ??= new FloatPlugin();
        else if (t1 == typeof(Color)) plugin = _colorPlugin ??= new ColorPlugin();
        else if (t1 == typeof(int)) plugin = _intPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(Vector4)) plugin = _vector4Plugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(Rect)) plugin = _rectPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(RectOffset)) plugin = _rectOffsetPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(uint)) plugin = _uintPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(string)) plugin = _stringPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(Color2)) plugin = _color2Plugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(long)) plugin = _longPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(ulong)) plugin = _ulongPlugin ?? throw new NoImpl(0x48324e0);
        else if (t1 == typeof(double)) plugin = _doublePlugin ?? throw new NoImpl(0x48324e0);
        return plugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
    }
    public static ABSTweenPlugin<T1, T2, TPlugOptions> GetCustomPlugin<TPlugin, T1, T2, TPlugOptions>() where TPlugin : ITweenPlugin, new() where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    [Rva(0x4517ed0)] public static void PurgeAll() { throw new NoImpl(0x4517ed0); }
}
