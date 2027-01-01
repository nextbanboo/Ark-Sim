using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ManageAttachListenerAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _sourceType;
        public string _abilityName;
        public bool _removeTileListener;
        public bool _assignCastedTimesToBb;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11abaf0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ab730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _ownerType) as Unit;
        if (unit == null || !unit.alive) return false;
        var source = GetActionTarget(ref snapshot, _sourceType) as Unit;
        if (source == null || !source.alive) return false;
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        var ability = source.TryFindFirstAttachedAbility<Abilities.AttachListenerToTileAbility>(name);
        if (ability == null) return false;
        if (_removeTileListener) ability.RemoveTileListener(unit.rootTile);
        if (_assignCastedTimesToBb && !string.IsNullOrEmpty(_blackboardKey))
            blackboard.Assign(_blackboardKey, (float)ability.GetTileCastedTimes(unit.rootTile));
        return true;
    }
        [Rva(0x11aba30)] public ManageAttachListenerAbility() { throw new NoImpl(0x11aba30); }
    }
}
