using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptCharacterSkill : ActionNode
    {
        public bool _switchOutFromSkillState;
        public bool _interruptSkillSelf;
        public ActionTargetType _charFrom;
        public bool _resetAbilityCooldown;
        public bool _resetAbilityCooldownIgnoreAffecting;

        public override SourceType allowedSource
        {
            [Rva(0x1116b00)] get { return SourceType.ALL; }
        }
        [Rva(0x1116830)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_charFrom) as Character;if(c==null)return false;var s=c.skill;if(s!=null){if(s.isAffecting){if(_interruptSkillSelf)s.InterruptIfNot();s.ability.StopAffect();if(_resetAbilityCooldown)s.ability.ResetCooldown(false);}if(_resetAbilityCooldownIgnoreAffecting)s.ability.ResetCooldown(false);}if(_switchOutFromSkillState)c.SwitchOutFromSkillState();return true; }
        [Rva(0x1116a90)] public InterruptCharacterSkill() { throw new NoImpl(0x1116a90); }
    }
}
