using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class DOTweenWrapper : ITweenHandler
{
    public DG.Tweening.Tween m_internalTween;

    [Rva(0x596fb0)] public DOTweenWrapper(DG.Tweening.Tween tween) { m_internalTween=tween; }
    [Rva(0x19c6c70)] public bool IsActive() { return DG.Tweening.TweenExtensions.IsActive(m_internalTween); }
    [Rva(0x19c6c80)] public void Kill(bool complete) { DG.Tweening.TweenExtensions.Kill(m_internalTween,complete); }
    [Rva(0x19c6c90)] public static ITweenHandler Wrap(DG.Tweening.Tween tween) { return new DOTweenWrapper(tween); }
    protected DOTweenWrapper() { } // Placeholder: for subclasses and for loading snapshots
}
