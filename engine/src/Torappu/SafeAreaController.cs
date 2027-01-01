using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SafeAreaController
{
    public const int MAX_NOTCH_PADDING = 130;
    public const float MIN_PAD_RATIO = 1.77777779f;
    public const string SAFE_PADDING_PREF_KEY = "SafeAreaController_safe_padding";
    public static Torappu.SafeArea.Core.SafeAreaImpl s_impl;
    public static SafeRect s_safeRect;
    public static bool s_isInited;
    public static bool s_isIniting;
    public static List<ISafeAreaListener> s_safeRectListeners;
    public static int s_cachedScreenWidth;
    public static int s_cachedScreenHeight;
    public static int s_desiredPadValue;

    public static Torappu.SafeArea.Core.SafeAreaImpl impl
    {
        [Rva(0x6a48490)] [Visual] get { return default; }
    }
    public static bool isInited
    {
        [Rva(0x6a485c0)] [Visual] get { return default; }
    }
    public static SafeRect safeRect
    {
        [Rva(0x6a48860)] [Visual] get { return default; }
    }
    public static int width
    {
        [Rva(0x6a48900)] [Visual] get { return default; }
    }
    public static int height
    {
        [Rva(0x6a483c0)] [Visual] get { return default; }
    }
    public static float safeRectRatio
    {
        [Rva(0x6a48650)] [Visual] get { return default; }
    }
    [Rva(0x6a47620)] [Visual] public static void InitSafeRect(MonoBehaviour behavior, Action onSuc) { }
    [Rva(0x6a47350)] [Visual] public static int GetDesiredPadding() { return default; }
    [Rva(0x6a47400)] [Visual] public static Vector2 GetMaskPadding(UnityEngine.UI.CanvasScaler scaler) { return default; }
    [Rva(0x6a471b0)] [Visual] public static void ChangeSafePaddingConfig(int newSafePadding) { }
    [Rva(0x6a47840)] [Visual] public static void RegisterSafeAreaListener(ISafeAreaListener listener) { }
    [Rva(0x6a479b0)] [Visual] public static void UnregisterSafeAreaListener(ISafeAreaListener listener) { }
    [Rva(0x6a47a70)] [Visual] public static void UpdateScreenSize() { }
    [Rva(0x6a47ed0)] [Visual] public static IEnumerator _InitCorouine(Action onSuc) { return default; }
    [Rva(0x6a481a0)] [Visual] public static bool _TryGetSafePaddingFromConfig(out int padding) { padding = default; return default; }
    [Rva(0x6a47c20)] [Visual] public static SafeRect _CacheAndFixSafeRect(int desiredPadding, int screenW, int screenH) { return default; }
    [Rva(0x6a47fa0)] [Visual] public static void _NotifySafeRectUpdated(SafeRect safeRect) { }
    [Rva(0x6a48340)] [Visual] public SafeAreaController() { }
    static SafeAreaController() { } // .cctor 0x6a48240: static data is imported from original memory
}
