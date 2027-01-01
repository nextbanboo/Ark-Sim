using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _checkCanUseAblityFlag;
        public bool _castDirectly;
        public bool _useFirstActiveAbility;
        public bool _useCastResult;
        public bool _triggerHostAbility;
        public bool _notInterruptAbilityIfCasting;

        public override SourceType allowedSource
        {
            [Rva(0x12322c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1231ef0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _ownerType) as Unit;
        if (unit == null) return false;
        if (_triggerHostAbility)
        {
            var host = BattleController.instance.unitManager.GetFirstCharacterByUid(((Character)unit).tokenOrHostUid);
            if (host != null) unit = host;
        }
        if (_checkCanUseAblityFlag && !unit.canUseAtkOrCbt) return false;
        var target = GetActionTarget(ref snapshot, _targetType);
        var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
        if (string.IsNullOrEmpty(name)) return false;
        if (!unit.TryFindFirstAttachedAbility(name, out var ability, _useFirstActiveAbility)) return false;
        if (_notInterruptAbilityIfCasting && ability.isCasting) return false;
        bool result = _castDirectly ? ability.CastDirectly(null, true) : ability.CastToTarget(target, null, true);
        return !_useCastResult || result;
    }
        [Rva(0x1232220)] public TriggerAbility() { throw new NoImpl(0x1232220); }
    }
}
