using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IDeckAura
{
    string key { get; }
    int priority { get; }
    void OnEnable(Deck deck);
    void OnDisable(Deck deck);
    void OnDirty(Deck deck);
}
