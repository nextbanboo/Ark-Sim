using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FinishEffectViaOwnerBuff : Effect.Behaviour
{
    public string _buffId;
    public bool _pauseInsteadOfFinish;
    public bool _enableIfBuffExistsAgain;
    public bool _useBehaviourPause;
    public bool _invertPause;

    public bool pauseInsteadOfFinish
    {
        [Rva(0x12b2090)] [Visual] get { return default; }
    }
    [Rva(0x12b1d10)] [Visual] public void Update() { }
    [Rva(0x12b1c60)] [Visual] public void SetPause(bool pause) { }
    [Rva(0x12b2030)] [Visual] public FinishEffectViaOwnerBuff() { }
}
