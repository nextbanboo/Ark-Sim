using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAbilityBlackboard : ActionNode
    {
        public string _blackboardKeys;
        public string _fromBlackboardKeys;
        public bool fromAbilityBlackBoard;
        public bool _fromBuffBlackboard;
        public string _buffKey;
        public float _value;
        public bool _useSnapshotAbility;
        public bool _useOtherAbility;
        public string _abilityName;
        public ActionTargetType _abilityOwnerType;
        public bool _isUpdateSelector;
        public bool _assignString;
        public string _stringValue;

        public bool useFromBlackboardKeys
        {
            [Rva(0x122e2b0)] get { throw new NoImpl(0x122e2b0); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x122e1f0)] get { return SourceType.ALL; }
        }
        public bool useOtherAbility
        {
            [Rva(0x122e310)] get { return _useOtherAbility; }
        }
        public bool assignString
        {
            [Rva(0x122e250)] get { return _assignString; }
        }
        [Rva(0x122dc80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            Ability ability;
            if (!_useOtherAbility)
            {
                if (_useSnapshotAbility) ability = snapshot.ability;
                else
                {
                    if (snapshot.buff == null) return false;
                    ability = snapshot.buff.ability;
                }
            }
            else
            {
                var owner = GetActionTarget(ref snapshot, _abilityOwnerType) as Unit;
                if (owner == null) return false;
                var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
                if (string.IsNullOrEmpty(name)) return false;
                owner.TryFindFirstAttachedAbility(name, out ability, false);
            }
            if (string.IsNullOrEmpty(_blackboardKeys) || ability == null || ability.blackboard == null) return false;
            if (fromAbilityBlackBoard) blackboard = ability.blackboard;
            else if (_fromBuffBlackboard && !string.IsNullOrEmpty(_buffKey))
            {
                var owner = GetActionTarget(ref snapshot, ActionTargetType.BUFF_OWNER);
                if (owner == null) return false;
                var buff = owner.buffContainer.GetFirstBuffByKey(_buffKey);
                if (buff == null || buff.blackboard == null) return false;
                blackboard = buff.blackboard;
            }
            if (_assignString)
            {
                if (string.IsNullOrEmpty(_fromBlackboardKeys) || blackboard == null || !blackboard.TryGetString(_fromBlackboardKeys, out var value))
                    ability.blackboard.Assign(_blackboardKeys, _stringValue);
                else ability.blackboard.Assign(_blackboardKeys, value);
            }
            else
            {
                if (string.IsNullOrEmpty(_fromBlackboardKeys) || blackboard == null || !blackboard.TryGetFP(_fromBlackboardKeys, out var value))
                    ability.blackboard.Assign(_blackboardKeys, _value);
                else ability.blackboard.Assign(_blackboardKeys, value);
            }
            if (_isUpdateSelector) ability.UpdateSelector();
            return true;
        }
        [Rva(0x122e160)] public ModifyAbilityBlackboard() { throw new NoImpl(0x122e160); }
    }
}
