using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public static partial class ProjectileSourceTracker
{
    [Rva(0xe1b600)] public static Character GetCurrentLive(ref ObjectPtr<Character> cachedSource, uint cardUid) { { if (cachedSource.isValid) { var c = cachedSource.Lock(); if (c != null && c.alive) return c; } if (cardUid == 0 || !BattleController.hasInstance) return null; using (var list = BattleController.instance.unitManager.GetCharactersByCardUid_DISPOSE(cardUid)) { for (int i = 0; i < list.Count; i++) { var c = list[i] as Character; if (c != null && c.alive) { cachedSource = ObjectPtr.Wrap(c); return c; } } } return null; } }
}
