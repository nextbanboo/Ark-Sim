using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateAbilityCoolDown : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _loadFromBlackboard;
        public string _coolDownKey;
        public bool _useNewPeriod;
        public float _newPeriod;
        public bool _loadAbilityFromBlackboard;
        public bool _useSkillAbility;
        public bool _waitFirstPeriod;
        public bool _useAbilityBlackboard;
        public bool _keepPassedTime;
        public bool _useOriginalCooldown;

        public bool loadFromBlackboard
        {
            [Rva(0x1268760)] get { throw new NoImpl(0x1268760); }
        }
        public bool useNewPeriod
        {
            [Rva(0x12687d0)] get { return _useNewPeriod; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1268700)] get { return SourceType.ALL; }
        }
        [Rva(0x1268200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1268200); }
        [Rva(0x1268640)] public UpdateAbilityCoolDown() { throw new NoImpl(0x1268640); }
    }
}
