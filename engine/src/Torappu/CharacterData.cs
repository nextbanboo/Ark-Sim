using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharacterData
{
    public string name;
    public string description;
    public int sortIndex;
    public SpecialOperatorTargetType spTargetType;
    public string spTargetId;
    public bool canUseGeneralPotentialItem;
    public bool canUseActivityPotentialItem;
    public string potentialItemId;
    public string activityPotentialItemId;
    public string classicPotentialItemId;
    public string nationId;
    public string groupId;
    public string teamId;
    public PowerData mainPower;
    public PowerData[] subPower;
    public string displayNumber;
    public string appellation;
    public BuildableType position;
    public string[] tagList;
    public string itemUsage;
    public string itemDesc;
    public string itemObtainApproach;
    public bool isNotObtainable;
    public bool isSpChar;
    public int maxPotentialLevel;
    public RarityRank rarity;
    public ProfessionCategory profession;
    public string subProfessionId;
    public TraitDataBundle trait;
    public PhaseData[] phases;
    public MainSkill[] skills;
    public Dictionary<string, bool> displayTokenDict;
    public TalentDataBundle[] talents;
    public PotentialRank[] potentialRanks;
    public AttributesDeltaKeyFrame favorKeyFrames;
    public SkillLevelCost[] allSkillLvlup;

    public string minPowerId
    {
        [Rva(0x2467020)] get { throw new NoImpl(0x2467020); }
    }
    public string maxPowerId
    {
        [Rva(0x2466fa0)] get { throw new NoImpl(0x2466fa0); }
    }
    [Rva(0x2372bc0)] public bool ShouldSerializeclassicPotentialItemId() { throw new NoImpl(0x2372bc0); }
    [Rva(0x2466ef0)] public bool ShouldSerializedisplayTokenDict() { throw new NoImpl(0x2466ef0); }
    [Rva(0x2466f50)] public bool ShouldSerializesubPower() { throw new NoImpl(0x2466f50); }
    [Rva(0x2466cf0)] public string GetRawDescriptionFormatByTraitBlackboard(int level, EvolvePhase phase, int potential) { throw new NoImpl(0x2466cf0); }
    [Rva(0x2466cd0)] public string GetPowerIdByLevel(HandbookTeamDB.PowerLevel level) { throw new NoImpl(0x2466cd0); }
    [Rva(0x2466c30)] public static string GetMinPowerId(PowerData power) { throw new NoImpl(0x2466c30); }
    [Rva(0x52acc0)] public CharacterData() { }

    public partial class AttributesKeyFrame : KeyFrames<AttributesData>
    {
        [Rva(0x2464000)] public override AttributesData LerpData(KeyFrames<AttributesData, AttributesData>.KeyFrame from, KeyFrames<AttributesData, AttributesData>.KeyFrame to, int level) { throw new NoImpl(0x2464000); }
        [Rva(0x24640d0)] public AttributesKeyFrame() { throw new NoImpl(0x24640d0); }
    }

    public partial class AttributesDeltaKeyFrame : KeyFrames<AttributesDeltaData, AttributesData>
    {
        [Rva(0x2463ef0)] public override AttributesData LerpData(KeyFrames<AttributesDeltaData, AttributesData>.KeyFrame from, KeyFrames<AttributesDeltaData, AttributesData>.KeyFrame to, int level) { throw new NoImpl(0x2463ef0); }
        [Rva(0x2463fc0)] public AttributesDeltaKeyFrame() { throw new NoImpl(0x2463fc0); }
    }

    public partial struct UnlockCondition : IComparable<UnlockCondition>
    {
        public EvolvePhase phase;
        public int level;

        [Rva(0x247cf60)] public bool Validate(int level, EvolvePhase phase) { throw new NoImpl(0x247cf60); }
        [Rva(0x247cec0)] public int CompareTo(UnlockCondition other) { throw new NoImpl(0x247cec0); }
    }

    public partial class TalentDataBundle
    {
        public TalentData[] candidates;

        [Rva(0x247bc90)] public bool TryGetTalent(int level, EvolvePhase phase, int potential, out TalentData talent) { throw new NoImpl(0x247bc90); }
        [Rva(0x247b610)] public static bool DoGetTalent(TalentData[] candidates, int level, EvolvePhase phase, int potential, out TalentData talent) { throw new NoImpl(0x247b610); }
        [Rva(0x247b850)] public bool TryGetInitTalent(out TalentData talentData) { throw new NoImpl(0x247b850); }
        [Rva(0x247ba40)] public bool TryGetNextTalent(int level, EvolvePhase phase, int potential, out TalentData talent) { throw new NoImpl(0x247ba40); }
        [Rva(0x52acc0)] public TalentDataBundle() { }
    }

    public partial class EquipTalentDataBundle : TalentDataBundle
    {
        public EquipTalentData[] candidates;

        [Rva(0x246c480)] public bool TryGetTalent(int level, EvolvePhase phase, int potential, out EquipTalentData equipTalent) { throw new NoImpl(0x246c480); }
        [Rva(0x52acc0)] public EquipTalentDataBundle() { }
    }

    public partial class TraitData
    {
        public UnlockCondition unlockCondition;
        public int requiredPotentialRank;
        public Blackboard blackboard;
        public string overrideDescripton;
        public string prefabKey;
        public string rangeId;

        public virtual string additionalDesc
        {
            [Rva(0x247c6e0)] get { throw new NoImpl(0x247c6e0); }
        }
        [Rva(0x247c420)] public string ConcatTraitDescription(string defaultDescription) { throw new NoImpl(0x247c420); }
        [Rva(0x247c520)] public TraitData Duplicate() { throw new NoImpl(0x247c520); }
        [Rva(0x247c680)] public TraitData() { throw new NoImpl(0x247c680); }
    }

    public partial class EquipTraitData : TraitData
    {
        public string additionalDescription;

        public override string additionalDesc
        {
            [Rva(0x246c880)] get { throw new NoImpl(0x246c880); }
        }
        [Rva(0x246c7e0)] public EquipTraitData() { throw new NoImpl(0x246c7e0); }
    }

    public partial class TraitDataBundle
    {
        public TraitData[] candidates;

        [Rva(0x247c390)] public bool TryGetTrait(int level, EvolvePhase phase, int potential, out TraitData trait) { throw new NoImpl(0x247c390); }
        [Rva(0x52acc0)] public TraitDataBundle() { }
    }

    public partial class EquipTraitDataBundle
    {
        public EquipTraitData[] candidates;

        [Rva(0x246c5e0)] public bool TryGetTrait(int level, EvolvePhase phase, int potential, out EquipTraitData equipTalent) { throw new NoImpl(0x246c5e0); }
        [Rva(0x52acc0)] public EquipTraitDataBundle() { }
    }

    public partial class PhaseData
    {
        public string characterPrefabKey;
        public string rangeId;
        public int maxLevel;
        public AttributesKeyFrame attributesKeyFrames;
        public ItemBundle[] evolveCost;

        [Rva(0x52acc0)] public PhaseData() { }
    }

    public partial class MainSkill
    {
        public string skillId;
        public string overridePrefabKey;
        public string overrideTokenKey;
        public SpecializeLevelData[] specializeLevelUpData;
        public UnlockCondition initialUnlockCond;

        [Rva(0x246fda0)] public bool TryGetUnlockCondition(int totalLvl, out UnlockCondition condition) { throw new NoImpl(0x246fda0); }
        [Rva(0x246fe70)] public MainSkill() { throw new NoImpl(0x246fe70); }

        public partial class SpecializeLevelData
        {
            public UnlockCondition unlockCond;
            public int lvlUpTime;
            public ItemBundle[] levelUpCost;

            [Rva(0x52acc0)] public SpecializeLevelData() { }
        }
    }

    public partial class PotentialRank
    {
        public TypeEnum type;
        public string description;
        public ExternalBuff buff;
        public ItemBundle[] equivalentCost;

        [Rva(0x52acc0)] public PotentialRank() { }

        public enum TypeEnum
        {
            BUFF = 0,
            CUSTOM = 1,
        }
    }

    public partial class SkillLevelCost
    {
        public UnlockCondition unlockCond;
        public ItemBundle[] lvlUpCost;

        [Rva(0x52acc0)] public SkillLevelCost() { }
    }

    public partial struct UniqueEquipPair
    {
        public string key;
        public int level;

        [Rva(0x247cdb0)] public UniqueEquipPair(string key, int level) : this() { this.key=key; this.level=level; }
        [Rva(0x75c010)] public static bool operator ==(UniqueEquipPair lhs, UniqueEquipPair rhs) { return string.Equals(lhs.key,rhs.key) && lhs.level==rhs.level; }
        [Rva(0x247cde0)] public static bool operator !=(UniqueEquipPair lhs, UniqueEquipPair rhs) { return lhs.key!=rhs.key || lhs.level!=rhs.level; }
    }

    public partial class MasterInfo
    {
        public string masterId;
        public int level;

        [Rva(0x52acc0)] public MasterInfo() { }
    }

    public partial struct PowerData
    {
        public string nationId;
        public string groupId;
        public string teamId;

    }
}
