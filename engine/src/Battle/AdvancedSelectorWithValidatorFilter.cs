using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithValidatorFilter : AdvancedSelector
{
    public List<ValidatorFilterSetting> _validatorFilterSettings;

    [Rva(0xa86fe0)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner,ability,validator); foreach(var s in _validatorFilterSettings){var bb=ability==null||ability.blackboard==null?new Blackboard():new Blackboard(ability.blackboard);s.validator.SetData(owner,bb,s.ignoreTargetSide);} }
    [Rva(0xa87280)] public override bool ValidateTarget(Entity target) { if(!base.ValidateTarget(target))return false;foreach(var s in _validatorFilterSettings){if(s.isMatched&&!s.validator.Validate(target))return false;if(!s.isMatched&&s.validator.Validate(target))return false;}return true; }
    [Rva(0xa87480)] public AdvancedSelectorWithValidatorFilter() { throw new NoImpl(0xa87480); }

    public partial class ValidatorFilterSetting
    {
        public TargetValidator validator;
        public bool isMatched;
        public bool ignoreTargetSide;

        [Rva(0x52acc0)] public ValidatorFilterSetting() { }
    }
}
