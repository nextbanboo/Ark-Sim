using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Fx;

public partial class FxDelay : MonoBehaviour
{
    public const string DELAY_FUNC = "_DelayFunc";
    public float _delayTime;
    public float m_playbackSpeed;
    public bool m_isWaiting;

    public float playbackSpeed
    {
        [Rva(0x5d9810)] [Visual] get { return default; }
        [Rva(0x5d9870)] [Visual] set { }
    }
    public float delayTime
    {
        [Rva(0x5d97b0)] [Visual] get { return default; }
    }
    [Rva(0x5d9570)] [Visual] public void OnEnable() { }
    [Rva(0x5d94b0)] [Visual] public void ForceToEnd() { }
    [Rva(0x5d9620)] [Visual] public void OnRecycle() { }
    [Rva(0x5d96b0)] [Visual] public void _DelayFunc() { }
    [Rva(0x5d9740)] [Visual] public FxDelay() { }
}
