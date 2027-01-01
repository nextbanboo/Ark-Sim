using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Leizi2Talent1CastToAttackRangeTiles : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _useFirstActiveAbility;
        public string _castTimesKey;
        public float _specialRangeCastDelay;
        public int _castTimes;

        public override SourceType allowedSource
        {
            [Rva(0x12615d0)] get { return SourceType.ALL; }
        }
        [Rva(0x12612b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var owner = GetActionTarget(ref snapshot, _ownerType) as Unit;
            if (owner == null) return false;
            var name = blackboard.GetStringOrDefault("ability_name", _abilityName, false);
            if (string.IsNullOrEmpty(name)) return false;
            if (!owner.TryFindFirstAttachedAbility(name, out var ability, _useFirstActiveAbility)) return false;
            var leizi = ability as Abilities.Leizi2Talent1Ability;
            if (leizi == null) return false;
            int times = blackboard.GetIntOrDefault(_castTimesKey, _castTimes, true);
            leizi.CastToAttackRangeTiles(times, _specialRangeCastDelay);
            return true;
        }
        [Rva(0x1261530)] public Leizi2Talent1CastToAttackRangeTiles() { throw new NoImpl(0x1261530); }
    }
}
