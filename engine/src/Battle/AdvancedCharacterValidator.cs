using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedCharacterValidator : TargetValidator
{
    public BuildableType _buildableType;
    public bool _checkDeployPosition;
    public BuildableType _deployPositionFromData;
    public RarityRankMask _rarityMask;
    public bool _checkSkillAffecting;
    public bool _skillAffecting;
    public bool _checkHasSkill;
    public bool _hasSkill;
    public bool _checkSkillType;
    public SkillType _skillType;
    public bool _excludeSkillType;
    public bool _checkBlock;

    public bool checkDeployPosition
    {
        [Rva(0xab2680)] get { return _checkDeployPosition; }
    }
    [Rva(0xab1b80)] public override bool Validate(Entity target) { if(!base.Validate(target))return false;var c=target as Character;return c!=null&&_BuildableValidate(c)&&_DeployValidate(c)&&_RarityValidate(c)&&_SkillAffectingValidate(c)&&_HasSkillValidate(c)&&_SkillTypeValidate(c)&&_BlockValidate(c); }
    [Rva(0xab2150)] public bool _BuildableValidate(Character character) { return (int)(_buildableType&character.buildCondition.buildableType)>0; }
    [Rva(0xab21f0)] public bool _DeployValidate(Character character) { return !_checkDeployPosition||(int)(_deployPositionFromData&character.data.deployPositionFromData)>0; }
    [Rva(0xab2340)] public bool _RarityValidate(Character character) { return Misc.IndexBelongToBinaryMask((int)character.data.rarity,(int)_rarityMask); }
    [Rva(0xab23e0)] public bool _SkillAffectingValidate(Character character) { return !_checkSkillAffecting||character.hasSkill&&character.skill.isAffecting==_skillAffecting; }
    [Rva(0xab22a0)] public bool _HasSkillValidate(Character character) { return !_checkHasSkill||character.hasSkill==_hasSkill; }
    [Rva(0xab24d0)] public bool _SkillTypeValidate(Character character) { if(!_checkSkillType)return true;if(!character.hasSkill)return false;return (character.skill.data.skillType==_skillType)!=_excludeSkillType; }
    [Rva(0xab20a0)] public bool _BlockValidate(Character character) { return !_checkBlock||(character.blockedEnemies?.Count??0)>0; }
    [Rva(0xab25c0)] public AdvancedCharacterValidator() { throw new NoImpl(0xab25c0); }
}
