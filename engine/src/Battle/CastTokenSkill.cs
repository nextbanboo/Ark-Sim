using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastTokenSkill : CastSkill
{
    public bool _stopSpWhenTokenIsFull;

    [Rva(0x9e41d0)] public override void UpdateSpRecovery() { uint uid=owner.tokenOrHostUid;var card=BattleController.instance.GetDeck(owner).FindCard(uid);if(_stopSpWhenTokenIsFull && card!=null && card.isFull)registeredAsModifier=true;else base.UpdateSpRecovery(); }
    [Rva(0x9e4320)] public CastTokenSkill() { throw new NoImpl(0x9e4320); }
}
