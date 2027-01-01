using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshAttachListenerToTileAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _checkCanUseAblityFlag;
        public string _syncAbilityName;

        public override SourceType allowedSource
        {
            [Rva(0x122f9e0)] get { return SourceType.ALL; }
        }
        [Rva(0x122f690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _ownerType) as Unit;
        if (unit == null || !unit.alive) return false;
        if (_checkCanUseAblityFlag && !unit.canUseAtkOrCbt) return false;
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        var ability = unit.TryFindFirstAttachedAbility<Abilities.AttachListenerToTileAbility>(name);
        if (ability == null) return false;
        if (!string.IsNullOrEmpty(_syncAbilityName))
        {
            var other = unit.TryFindFirstAttachedAbility<Abilities.AttachListenerToTileAbility>(_syncAbilityName);
            if (other != null) ability.SyncStatusFromOtherAbility(other);
        }
        ability.RefreshTileStatus();
        return true;
    }
        [Rva(0x122f930)] public RefreshAttachListenerToTileAbility() { throw new NoImpl(0x122f930); }
    }
}
