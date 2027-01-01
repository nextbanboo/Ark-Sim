using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class ColorModifier : Effect.Behaviour
{
    public Color _color;
    public bool _pauseIfOwnerDisappear;

    public Color color
    {
        [Rva(0x129ec00)] [Visual] get { return default; }
    }
    [Rva(0x129e930)] [Visual] public override void OnPlay() { }
    [Rva(0x129ea60)] [Visual] public void Update() { }
    [Rva(0x129e680)] [Visual] public override void OnFinish() { }
    [Rva(0x129e7b0)] [Visual] public override void OnPaused(bool paused) { }
    [Rva(0x129eb50)] [Visual] public ColorModifier() { }
}
