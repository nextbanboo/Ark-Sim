using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleCharacterData : BattleEntityData
{
    public int level;
    public EvolvePhase evolvePhase;
    public int potentialRank;
    public int favorBattlePhase;
    public string prefabKey;
    public string rangeId;
    public CharSkinData skinData;
    public bool showSpIllust;
    public uint uniqueId;
    public ProfessionCategory profession;
    public SubProfessionData subProfessionData;
    public RarityRank rarity;
    public BuildableType deployPositionFromData;
    public string teamKey;
    public bool isToken;
    public bool isPredefined;
    public bool isHidden;
    public bool isAssistChar;
    public string tokenOrHostKey;
    public uint tokenOrHostUniqueId;
    public int tokenInitialCnt;
    public BuildCondition buildCondition;
    public int mainSkillIndex;
    public SkillData mainSkill;
    public List<TalentData> talents;
    public CharacterData.TraitData trait;
    public List<CharacterData.UniqueEquipPair> uniEquipQueries;
    public List<Torappu.Battle.UniEquip.UniEquip> uniEquips;
    public List<BattleUniEquipSetting> uniEquipSettings;
    public string nationId;
    public string groupId;
    public string teamId;
    public CharacterData.PowerData[] subPower;
    public SharedData shared;
    public Torappu.UI.AttackRangeDescModel? attackRangeDesc;
    public RuntimeData runtimeData;

    [Rva(0xb59ba0)] public string GetPrefabKey() { return string.IsNullOrEmpty(prefabKey)?id:prefabKey; }
    [Rva(0xb59b40)] public CharQuery GetCharQuery() { throw new NoImpl(0xb59b40); }
    [Rva(0xb59ac0)] public string GetAvatarId() { throw new NoImpl(0xb59ac0); }
    [Rva(0xb59c10)] public bool TryGetAttackRangeDescModel(Character characterOrNull, bool notLoadFromResource, out Torappu.UI.AttackRangeDescModel result) { throw new NoImpl(0xb59c10); }
    [Rva(0xb59240)] public bool CheckGroupTag(IList<string> groupTags) { bool result=false; for(int i=0;i<(groupTags?.Count??0);i++) result |= CheckGroupTag(groupTags[i]);return result; }
    [Rva(0xb59420)] public bool CheckGroupTag(string groupTag) { bool result=CheckGroupTagExceptExtraTag(groupTag); if(runtimeData.extraGroupTags!=null && runtimeData.extraGroupTags.Count>0) result=result || runtimeData.extraGroupTags.Contains(groupTag);return result; }
    [Rva(0xb58ff0)] public bool CheckGroupTagExceptExtraTag(string groupTag) { bool result=false; if(!string.IsNullOrEmpty(nationId))result=string.Equals(nationId,groupTag); if(!string.IsNullOrEmpty(groupId)) result |= string.Equals(groupId,groupTag); if(!string.IsNullOrEmpty(teamId))result=string.Equals(teamId,groupTag)||result; if(subPower==null)return result; foreach(var p in subPower){if(!string.IsNullOrEmpty(p.nationId))result=string.Equals(p.nationId,groupTag)||result;}foreach(var p in subPower){if(!string.IsNullOrEmpty(p.groupId))result=string.Equals(p.groupId,groupTag)||result;}foreach(var p in subPower){if(!string.IsNullOrEmpty(p.teamId))result=string.Equals(p.teamId,groupTag)||result;}return result; }
    [Rva(0xb59bd0)] public Signiture TakeSigniture() { return new Signiture{charId=id,uniqueId=uniqueId}; }
    [Rva(0xb594d0)] public bool CheckSubprofessionTag(string subprofessionTag) { throw new NoImpl(0xb594d0); }
    [Rva(0xb59500)] public BattleCharacterData Duplicate() { throw new NoImpl(0xb59500); }
    [Rva(0xb59e70)] public BattleCharacterData() { throw new NoImpl(0xb59e70); }

    public partial struct Signiture : IEquatable<Signiture>
    {
        public uint uniqueId;
        public string charId;

        [Rva(0xb66b00)] public bool Equals(Signiture other) { throw new NoImpl(0xb66b00); }
        [Rva(0xb66b20)] public System.Text.StringBuilder ToStringBuilder() { throw new NoImpl(0xb66b20); }
    }

    public partial class SharedData
    {
        public int skillTriggerCnt;
        public int spScaleCnt;
        public int? originCost;
        public int buildCnt;
        public int deathCnt;
        public List<ObjectPtr<Projectile>> managedProjectiles;
        public Entity.FinishReason lastFinishReason;
        public ProfessionCategory extraProfession;
        public Blackboard blackboard;
        public object extraDatas;
        public Dictionary<string, Blackboard> externalBlackboardDict;
        public GridPosition? originPos;

        [Rva(0xb66a40)] public SharedData() { throw new NoImpl(0xb66a40); }
    }

    public partial class RuntimeData
    {
        public List<DynamicAbilityData> dynamicAbilities;
        public string overrideAvatarID;
        public List<string> extraGroupTags;
        public MapLayer mapLayer;

        [Rva(0xb65180)] public RuntimeData() { throw new NoImpl(0xb65180); }
    }
}
