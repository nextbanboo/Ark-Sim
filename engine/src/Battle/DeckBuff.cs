using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct DeckBuff
{
    public Deck.Card.CardEffectType cardEffectType;
    public Deck.Card.DeckBuffLifeType lifeType;
    public bool affectInHand;
    public bool affectOutOfHand;
    public bool wontSpawnWhenRallyPointSwitch;
    public bool showToastWhenAffect;
    public string cardAnimWhenDeckbuffAdd;
    public bool ignoreSpecialBuild;
    public BuffData buff;
    public string skinId;

    [Rva(0x71da70)] public bool CheckAffectInDeckAndDummy() { return buff != null && buff.templateKey == "empty"; }
    [Rva(0x71db10)] public bool CheckAffectInHand() { throw new NoImpl(0x71db10); }
    [Rva(0x71d9e0)] public bool CheckAffectGetOffHand() { throw new NoImpl(0x71d9e0); }
    [Rva(0x71dba0)] public string GetOverrideEffectKey() {
        if (buff == null || string.IsNullOrEmpty(skinId) || string.IsNullOrEmpty(buff.overrideEffectKey)) return null;
        if (!BattleController.hasInstance) return null;
        var controller = BattleController.instance.skinHookerDataController;
        var key = buff.overrideEffectKey;
        if (!controller.TryGetData(skinId, out var data)) return null;
        return BattleUtil.TryHookEffect(data.replaceEffectPairs, key, out var result) ? result : null;
    }
}
