using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class UISafeAreaMask : SingletonMonoBehaviour<UISafeAreaMask>, ISingletonNotAutoCreate, ISafeAreaListener
{
    public RectTransform _panelLeft;
    public RectTransform _panelRight;
    public UnityEngine.UI.CanvasScaler _scaler;
    public Canvas _canvas;
    public Camera _camera;
    public bool m_isShown;
    public ListSet<SafeAreaMaskCond> m_hideCondSet;

    [Rva(0x1e570f0)] [Visual] public void Start() { }
    [Rva(0x1e56ec0)] [Visual] public override void OnDestroy() { }
    [Rva(0x1e57180)] [Visual] public void Update() { }
    [Rva(0x1e56f60)] [Visual] public void OnSafeRectUpdated(SafeRect rect) { }
    [Rva(0x1e56da0)] [Visual] public static void Display(SafeAreaMaskCond condition, bool isShow) { }
    [Rva(0x1e56fe0)] [Visual] public static void ShowIfNeeded() { }
    [Rva(0x1e572a0)] [Visual] public void _ShowIfNeeded() { }
    [Rva(0x1e573e0)] [Visual] public void _UpdateLayout() { }
    [Rva(0x1e57310)] [Visual] public void _UpdateDisplayStatus() { }
    [Rva(0x1e57200)] [Visual] public void _EnableCoreComponents(bool isEnable) { }
    [Rva(0x1e57580)] [Visual] public UISafeAreaMask() { }
}
