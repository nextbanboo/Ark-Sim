using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class PlayerPrefs
{
    [Rva(0x6ec3b60)] [Visual] public static bool TrySetInt(string key, int value) { return default; }
    [Rva(0x6ec3ba0)] [Visual] public static bool TrySetSetString(string key, string value) { return default; }
    [Rva(0x6ec3a20)] [Visual] public static void SetInt(string key, int value) { }
    [Rva(0x6ec38b0)] [Visual] public static int GetInt(string key, int defaultValue) { return default; }
    [Rva(0x6ec3870)] [Visual] public static int GetInt(string key) { return default; }
    [Rva(0x6ec3820)] [Visual] public static float GetFloat(string key, float defaultValue) { return default; }
    [Rva(0x6ec3ac0)] [Visual] public static void SetString(string key, string value) { }
    [Rva(0x6ec3960)] [Visual] public static string GetString(string key, string defaultValue) { return default; }
    [Rva(0x6ec38f0)] [Visual] public static string GetString(string key) { return default; }
    [Rva(0x6ec39b0)] [Visual] public static bool HasKey(string key) { return default; }
    [Rva(0x6ec37e0)] [Visual] public static void DeleteKey(string key) { }
    [Rva(0x6ec37b0)] [Visual] public static void DeleteAll() { }
    [Rva(0x6ec39f0)] [Visual] public static void Save() { }
    protected PlayerPrefs() { } // Placeholder: for subclasses and for loading snapshots
}
