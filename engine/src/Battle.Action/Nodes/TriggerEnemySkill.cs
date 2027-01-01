using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerEnemySkill : ActionNode
    {
        public string _skillName;
        public bool _checkSkillActive;
        public bool _checkSkillReady;
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;
        public bool _interruptCurAbility;
        public bool _interruptCurAbilityUnlessItIsExpectedAbility;
        public bool _assignCombatAbility;
        public bool _forceFindTargetBySkillSelector;
        public bool _clearPalsyingBuffBeforeTrigger;
        public bool _tryCastDirectlyWhenNoTarget;

        public override SourceType allowedSource
        {
            [Rva(0x1295cc0)] get { return SourceType.ALL; }
        }
        [Rva(0x1295780)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_ownerType) as Enemy;if(u==null)return false;var key=blackboard.GetStringOrDefault("skill_name",_skillName,false);if(string.IsNullOrEmpty(key)||!u.TryFindFirstEnabledEnemySkill(key,out var skill,_checkSkillActive))return false;if(_checkSkillReady&&!skill.CheckAvailable())return false;var ab=skill.ability;if(ab==null)return false;Entity target=null;if(_forceFindTargetBySkillSelector&&ab.selector!=null){using(var l=ab.selector.FindTargets_DISPOSE(u))if(CollectionExtensions.SafeCount(l)>0)target=l[0];}else target=GetActionTarget(ref snapshot,_targetType);if(target==null&&!_tryCastDirectlyWhenNoTarget)return false;if(_clearPalsyingBuffBeforeTrigger)u.RemoveAllBuffsWithCertainAbnormalFlag((AbnormalFlag)40);var last=u.lastAttackOrCombatAbility;if(last!=null&&(_interruptCurAbility||_interruptCurAbilityUnlessItIsExpectedAbility&&last!=skill.ability))last.InterruptIfNot();return u.TriggerEnemySkill(skill.ability,target,skill,_assignCombatAbility); }
        [Rva(0x1295c50)] public TriggerEnemySkill() { throw new NoImpl(0x1295c50); }
    }
}
