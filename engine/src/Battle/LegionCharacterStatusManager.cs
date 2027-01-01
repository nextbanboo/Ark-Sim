using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LegionCharacterStatusManager
{
    public LegionCharacterStatus m_sharedStatus;
    public Dictionary<uint, LegionCharacterStatus> m_characterStateDict;
    public Queue<LegionCharacterStatus> m_statusReusePool;
    public List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> m_uiCachedProfessionStatusList;
    public Dictionary<ProfessionCategory, int> m_uiCachedProfessionStatusDict;
    public Dictionary<uint, CharacterStatusInfo> m_charStatusInfoDict;
    public Torappu.Battle.GameMode.GameModeFactory.LegionGameMode m_legionMode;
    public int m_originMaxProfessionLevel;
    public int m_originProfessionLevelAdd;
    public System.Text.StringBuilder m_buffInfoString;
    public const string FORMAT_BUFF_INFO = "{0} x{1}\n";

    [Rva(0x761a30)] public void Init(Torappu.Battle.GameMode.GameModeFactory.LegionGameMode legionMode) { throw new NoImpl(0x761a30); }
    [Rva(0x7625d0)] public void ResetCharStatusInfo(List<BattleCharacterData> charDataList) { throw new NoImpl(0x7625d0); }
    [Rva(0x762cc0)] public int _GetCharLevelDefaultAddCnt(Character character) { throw new NoImpl(0x762cc0); }
    [Rva(0x761850)] public int GetStatusBuffMaxCnt(Character character) { throw new NoImpl(0x761850); }
    [Rva(0x761ec0)] public void ModifyProfessionBuffMaxCnt(Character character, int addValue, bool isReset) { throw new NoImpl(0x761ec0); }
    [Rva(0x761d00)] public void ModifyProfessionBuffDefaultAddCnt(Character character, int addValue, bool isReset) { throw new NoImpl(0x761d00); }
    [Rva(0x762ea0)] public LegionCharacterStatus _GetOwnerStatus(uint uid) { throw new NoImpl(0x762ea0); }
    [Rva(0x761470)] public LegionCharacterStatus GetOwnerStatus(Character character, bool initIfNull) { throw new NoImpl(0x761470); }
    [Rva(0x762dd0)] public LegionCharacterStatus _GetOwnerStatusByKey(uint stateKey) { throw new NoImpl(0x762dd0); }
    [Rva(0x7620b0)] public void OnCardRecycleClearStatus(uint stateKey) { throw new NoImpl(0x7620b0); }
    [Rva(0x762310)] public void ReplaceCharacter(Character source, Character target) { throw new NoImpl(0x762310); }
    [Rva(0x760900)] public void AddTargetProfessionLevelDirectly(ProfessionCategory profession, Character target, int levelCount) { throw new NoImpl(0x760900); }
    [Rva(0x7627b0)] public void TemporaryAddEachProfessionStatus(Character target) { throw new NoImpl(0x7627b0); }
    [Rva(0x760ba0)] public void FinishTemporaryProfessionStatus(Character target) { throw new NoImpl(0x760ba0); }
    [Rva(0x760a90)] public void ClearTargetProfessionLevel(Character character) { throw new NoImpl(0x760a90); }
    [Rva(0x762260)] public void RefreshTargetProfessionBuff(Character character) { throw new NoImpl(0x762260); }
    [Rva(0x761b20)] public void KeepCharacterStatus(Character source) { throw new NoImpl(0x761b20); }
    [Rva(0x761bb0)] public void MarkCharReturnToHandAndKeepStatues(Character source, bool isRedrawOnReplace) { throw new NoImpl(0x761bb0); }
    [Rva(0x760ca0)] public string GetCharacterProfessionBuffInfo(Character character) { throw new NoImpl(0x760ca0); }
    [Rva(0x761350)] public List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> GetCharacterProfessionStatus(uint characterUid) { throw new NoImpl(0x761350); }
    [Rva(0x760f30)] public List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> GetCharacterProfessionStatusWithHighLight(Character fromTarget, Character toTarget, List<ProfessionCategory> hlList) { throw new NoImpl(0x760f30); }
    [Rva(0x761700)] public int GetProfessionBuffNum(Character character) { throw new NoImpl(0x761700); }
    [Rva(0x7619a0)] public int GetStatusProfessionCnt(Character character) { throw new NoImpl(0x7619a0); }
    [Rva(0x761790)] public int GetSpecifiedProfessionStatusBuffCnt(Character character, ProfessionCategory queryProfession) { throw new NoImpl(0x761790); }
    [Rva(0x762bd0)] public LegionCharacterStatus _CreateCharacterStatus(float hatred) { throw new NoImpl(0x762bd0); }
    [Rva(0x763580)] public void _RemoveCharacterStatus(uint stateKey) { throw new NoImpl(0x763580); }
    [Rva(0x7628c0)] public LegionCharacterStatus _AddTargetProfessionLevel(ProfessionCategory profession, Character fromTarget, Character toTarget, int levelCount, bool refreshDict) { throw new NoImpl(0x7628c0); }
    [Rva(0x7630c0)] public void _RefreshLegionAbilityByName(Character character, string abilityName) { throw new NoImpl(0x7630c0); }
    [Rva(0x763240)] public void _RefreshUiCachedProfessionBuffStatus(LegionCharacterStatus status, List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> refreshList) { throw new NoImpl(0x763240); }
    [Rva(0x762f70)] public void _LogProfessionBuffLevel(Character character) { throw new NoImpl(0x762f70); }
    [Rva(0x7636b0)] public LegionCharacterStatusManager() { throw new NoImpl(0x7636b0); }

    public partial struct CharacterStatusInfo
    {
        public int maxProfessionLevel;
        public int professionLevelAdd;

    }

    public partial struct StatusKeyValuePair
    {
        public ProfessionCategory Key;
        public int Value;

        [Rva(0x533de0)] public StatusKeyValuePair(ProfessionCategory professionKey, int level) : this() { Key=professionKey;Value=level; }
    }

    public partial class LegionCharacterStatus
    {
        public static HashSet<ProfessionCategory> m_sharedSet;
        public List<StatusKeyValuePair> statusList;
        public List<StatusKeyValuePair> tempStatusList;
        public Dictionary<ProfessionCategory, int> m_tmpStatusDic;
        public int statusLevel;
        public int tmpStatusLevel;

        public float hatred { get; set; }
        public bool keepStatusOnce { get; set; }
        public ProfessionCategory lastStatusProfession
        {
            [Rva(0x764cf0)] get { throw new NoImpl(0x764cf0); }
        }
        [Rva(0x764920)] public void Reset() { throw new NoImpl(0x764920); }
        [Rva(0x763960)] public bool AddStatusLevel(ProfessionCategory professionKey, int num, int maxNum) { throw new NoImpl(0x763960); }
        [Rva(0x763e70)] public void FilterMaxLevel(int maxLevel) { throw new NoImpl(0x763e70); }
        [Rva(0x7642d0)] public int GetStatusLevel(ProfessionCategory key) { throw new NoImpl(0x7642d0); }
        [Rva(0x7648b0)] public int GetStatusTotalLevel() { throw new NoImpl(0x7648b0); }
        [Rva(0x764070)] public int GetSpecifiedProfessionStatusTotalLevel(ProfessionCategory queryProfession) { throw new NoImpl(0x764070); }
        [Rva(0x764570)] public int GetStatusProfessionCnt() { throw new NoImpl(0x764570); }
        [Rva(0x763ae0)] public void AddStatusToTmpStatusDic() { throw new NoImpl(0x763ae0); }
        [Rva(0x763ca0)] public void ClearTmpStatusDic() { throw new NoImpl(0x763ca0); }
        [Rva(0x763d40)] public void CopyFrom(LegionCharacterStatus fromStatus) { throw new NoImpl(0x763d40); }
        [Rva(0x764a80)] public LegionCharacterStatus() { throw new NoImpl(0x764a80); }
        static LegionCharacterStatus() { } // .cctor 0x7649f0: static data is imported from original memory
    }
}
