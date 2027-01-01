using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Kalts2S3TransportCharacterSelector : AdvancedSelector
{
    public PlayerSide _validPlayerSide;
    public bool _checkPlayerSideSameWithOwner;
    public bool _onlySelectTargetWithValidCardUid;

    [Rva(0xa7e870)] public override void OnPostFilter(List<Entity> candidates) { for(int i=(candidates?.Count??0)-1;i>=0;i--){var e=candidates[i];if(e!=null && e.playerSide!=(_checkPlayerSideSameWithOwner?owner.playerSide:_validPlayerSide)){candidates.RemoveAt(i);continue;}if(_onlySelectTargetWithValidCardUid){var c=e as Character;if(c==null || BattleController.instance.GetDeck(owner.playerSide).FindCard(c.cardUid)==null)candidates.RemoveAt(i);}}base.OnPostFilter(candidates); }
    [Rva(0xa7eb40)] public Kalts2S3TransportCharacterSelector() { throw new NoImpl(0xa7eb40); }
}
