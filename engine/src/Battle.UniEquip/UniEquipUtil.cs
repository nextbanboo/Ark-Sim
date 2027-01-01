using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UniEquip;

public static partial class UniEquipUtil
{
    public static List<ITalentOwner> s_talentOwner;

    [Rva(0xf4cba0)] public static void ClearStatic() { throw new NoImpl(0xf4cba0); }
    [Rva(0xf4c520)] public static bool CheckEquipValid(BattleEquipPerLevelPack data, int level, EvolvePhase phase) { throw new NoImpl(0xf4c520); }
    [Rva(0xf4eae0)] public static bool TryGetOverrideTraitData(BattleUniEquipData data, int level, EvolvePhase phase, int potential, out CharacterData.EquipTraitData overrideTraitData) { { overrideTraitData = null; if (data == null || data.overrideTraitDataBundle == null || CollectionExtensions.IsNullOrEmpty(data.overrideTraitDataBundle.candidates)) return false; return data.overrideTraitDataBundle.TryGetTrait(level, phase, potential, out overrideTraitData); } }
    [Rva(0xf4e680)] public static bool TryGetOverrideTalentData(BattleUniEquipData data, int level, EvolvePhase phase, int potential, out EquipTalentData addOrOverrideTalentData) { { addOrOverrideTalentData = null; if (data == null || data.addOrOverrideTalentDataBundle == null || CollectionExtensions.IsNullOrEmpty(data.addOrOverrideTalentDataBundle.candidates)) return false; return data.addOrOverrideTalentDataBundle.TryGetTalent(level, phase, potential, out addOrOverrideTalentData); } }
    [Rva(0xf4ef40)] public static bool TryGetUniEquipPackData(CharacterData.UniqueEquipPair query, out BattleEquipPerLevelPack result) { throw new NoImpl(0xf4ef40); }
    [Rva(0xf4e7b0)] public static bool TryGetOverrideTalentData(CharacterData.UniqueEquipPair query, int level, EvolvePhase phase, int potential, bool isToken, out List<TalentData> talents) { throw new NoImpl(0xf4e7b0); }
    [Rva(0xf4c850)] public static bool CheckFilter(BattleUniEquipData part, bool isToken) { throw new NoImpl(0xf4c850); }
    [Rva(0xf4ec10)] public static bool TryGetOverrideTraitData(CharacterData.UniqueEquipPair query, int level, EvolvePhase phase, int potential, bool isToken, out List<CharacterData.TraitData> trait) { throw new NoImpl(0xf4ec10); }
    [Rva(0xf4ce90)] public static string GetTraitDescription(CharacterData data, List<CharacterData.UniqueEquipPair> queries, bool isToken, int level, EvolvePhase evolvePhase, int potentialRank) { throw new NoImpl(0xf4ce90); }
    [Rva(0xf4cc60)] public static string GetTraitDescriptionInRichText(CharacterData data, List<CharacterData.UniqueEquipPair> queries, bool isToken, int level, EvolvePhase evolvePhase, int potentialRank) { throw new NoImpl(0xf4cc60); }
    [Rva(0xf4fd80)] public static bool _TryGetFirstEquipOverrideTraitData(CharacterData data, int level, EvolvePhase phase, int potential, List<CharacterData.UniqueEquipPair> queries, bool isToken, out string description) { throw new NoImpl(0xf4fd80); }
    [Rva(0xf4e1c0)] public static bool TryGetEquipTalentWithOrigin(CharacterData data, int level, EvolvePhase phase, int potential, List<CharacterData.UniqueEquipPair> currentQueries, List<CharacterData.UniqueEquipPair> targetQueries, out string equipTalentName, out string equipTalentDesc, out string originTalentDesc) { throw new NoImpl(0xf4e1c0); }
    [Rva(0xf4f200)] public static bool TryGetValidEquipTalent(int level, EvolvePhase phase, int potential, List<CharacterData.UniqueEquipPair> queries, bool isToken, out EquipTalentData equipTalentData) { throw new NoImpl(0xf4f200); }
    [Rva(0xf4fb10)] public static bool _TryGetEquipTalentHasDescription(int level, EvolvePhase phase, int potential, List<CharacterData.UniqueEquipPair> queries, bool isToken, out EquipTalentData equipTalentData) { throw new NoImpl(0xf4fb10); }
    [Rva(0xf4f930)] public static string _GetOriginTalentDesc(CharacterData data, int level, EvolvePhase phase, int potential, int talentIndex) { throw new NoImpl(0xf4f930); }
    [Rva(0xf4bf80)] public static void AddEquipTraitData(BattleCharacterData battleChar, UniEquip equip, int level, EvolvePhase phase, int potential, ref CharacterData.TraitData traitData) { throw new NoImpl(0xf4bf80); }
    [Rva(0xf4c200)] public static Ability AddTraitPrefab(IList<UniEquip> equips, int level, EvolvePhase phase, int potential, Transform parent, Action<string, GameObject> onEquipProcessed) {
        Ability trait = null;
        bool assigned = false;
        for (int i = 0; i < Torappu.CollectionExtensions.SafeCount(equips); i++)
        {
            var equip = equips[i];
            if ((int)equip.m_eData.target != 1 ||
                !TryGetOverrideTraitData(equip.eData, level, phase, potential, out _))
                continue;
            if (!_DoAddTrait(equip.eData.resKey, parent, out trait, out string name) || assigned)
            {
                DLog.LogError(string.Concat("Trait res is empty or already has a equip trait assigned before, resKey: ", equip.eData.resKey));
                return null;
            }
            onEquipProcessed(name, trait.gameObject);
            assigned = true;
        }
        return trait;
    }
    [Rva(0xf4f660)] public static bool _DoAddTrait(string resKey, Transform parent, out Ability newTrait, out string equipOriginName) { { newTrait = BattleController.instance.factory.AttachEquipIfNot(resKey, parent, "uni_equip_trait", out equipOriginName); if (!(newTrait == null)) return true; DLog.LogError("equip trait is missing"); return false; } }
    [Rva(0xf4ba70)] public static void AddEquipTalentData(BattleCharacterData battleChar, UniEquip equip, int level, EvolvePhase phase, int potential, IList<UniEquipTarget> equipTargetTypes, IList<TalentData> talentsData) { throw new NoImpl(0xf4ba70); }
    [Rva(0xf4cff0)] public static void ReplaceTalentPrefab(Unit unit, UnitMode[] unitModes, IList<UniEquip> equips, int level, EvolvePhase phase, int potential, Transform charDirection, Action<string, GameObject> onEquipProcessed) { s_talentOwner.Clear(); for(int i=0;i<(equips?.Count??0);i++){var eq=equips[i];if(eq.eData.target!=UniEquipTarget.TALENT || !TryGetOverrideTalentData(eq.eData,level,phase,potential,out var td))continue;
        string key=td.prefabKey, originName=string.Empty, newKey=_TryGetUniequipTalentKey(key,out var rootTalent);
        GameObject obj=null;var ids=td.validModeIndices;bool found=false;
        for(int k=0;k<(unit.talents?.Length??0);k++){var t=unit.talents[k];int index=t.parentMode!=null?t.parentMode.index:-1;
        if(t.name==key && (ids==null || ids.Length==0 || Array.IndexOf(ids,index)>=0)){if(_DoReplaceSingleTalent(t,eq,newKey,onEquipProcessed,out originName,out obj) && !s_talentOwner.Contains(unit))s_talentOwner.Add(unit);found=true;}}
        for(int k=0;k<(unitModes?.Length??0);k++){var mode=unitModes[k];int n=mode.talents.Length;for(int j=0;j<n;j++){var t=mode.talents[j];if(t.name!=key)continue;
        if(_DoReplaceSingleTalent(t,eq,newKey,onEquipProcessed,out originName,out obj)){if(!s_talentOwner.Contains(mode))s_talentOwner.Add(mode);if(!s_talentOwner.Contains(unit))s_talentOwner.Add(unit);}found=true;}}
        if(!found){if(rootTalent){if(_DoAddSingleTalent(charDirection,eq,newKey,onEquipProcessed,out originName,out obj)&& !s_talentOwner.Contains(unit))s_talentOwner.Add(unit);}
        else for(int k=0;k<(unitModes?.Length??0);k++){var mode=unitModes[k];if(ids!=null && ids.Length!=0 && Array.IndexOf(ids,mode.index)<0)continue;bool duplicate=false;foreach(var t in mode.talents){if(t.name==newKey){duplicate=true;break;}}if(duplicate)continue;
        var tr=mode._bodyTransform!=null?mode._bodyTransform:mode.transform;if(_DoAddSingleTalent(tr,eq,newKey,onEquipProcessed,out originName,out obj)){if(!s_talentOwner.Contains(mode))s_talentOwner.Add(mode);if(!s_talentOwner.Contains(unit))s_talentOwner.Add(unit);}}}
        foreach(var owner in s_talentOwner)if(owner!=null)owner.RecollectTalents();} }
    [Rva(0xf50090)] public static string _TryGetUniequipTalentKey(string rawTalentKey, out bool isRootTalent) { { if (rawTalentKey.EndsWith("_root")) { isRootTalent = true; rawTalentKey = rawTalentKey.Substring(0, rawTalentKey.Length - "_root".Length); } else isRootTalent = false; return "e" + rawTalentKey; } }
    [Rva(0xf4f800)] public static bool _DoReplaceSingleTalent(BasicTalent originTalent, UniEquip uniEquip, string renamedTalentKey, Action<string, GameObject> onEquipProcessed, out string equipOriginName, out GameObject equipObject) { { return _DoAddSingleTalent(originTalent.transform.parent, uniEquip, renamedTalentKey, onEquipProcessed, out equipOriginName, out equipObject); } }
    [Rva(0xf4f2f0)] public static bool _DoAddSingleTalent(Transform parentNode, UniEquip uniEquip, string renamedTalentKey, Action<string, GameObject> onEquipProcessed, out string equipOriginName, out GameObject equipObject) { { equipObject = null; var a = BattleController.instance.factory.AttachEquipIfNot(uniEquip.m_eData.resKey, parentNode, renamedTalentKey, out equipOriginName); if (a == null) { DLog.LogError("prefab doesn't contain an ability, prefabKey: " + uniEquip.m_eData.resKey); return false; } if (!(a.GetComponent<BasicTalent>() == null)) { equipObject = a.gameObject; if (!string.IsNullOrEmpty(equipOriginName) && equipObject != null && onEquipProcessed != null) onEquipProcessed(equipOriginName, equipObject); return true; } DLog.LogError("talent component missing"); return false; } }
    [Rva(0xf4dd20)] public static bool TryGetCurrentTalentData(CharacterData data, List<CharacterData.UniqueEquipPair> queries, bool isToken, int level, EvolvePhase phase, int potential, ref List<TalentData> talentDatas) { throw new NoImpl(0xf4dd20); }
    [Rva(0xf4cb20)] public static bool CheckIfEquipGainNewTalent(EquipTalentData equipTalentData) { throw new NoImpl(0xf4cb20); }
    static UniEquipUtil() { } // .cctor 0xf50190: static data is imported from original memory
}
