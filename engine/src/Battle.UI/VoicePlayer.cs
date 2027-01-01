using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial class VoicePlayer : IBattleModule
{
    public const int BATTLE_VOICE_TYPES_NUM = 8;
    public static CharWordShowType[] SKILL_CHARWORD_TYPES;
    public static BattleVoiceOption.BattleVoiceType[] VOICE_TYPES_TO_SHARE_CD_WITH_ALL_OTHERS;
    public BattleVoiceData m_data;
    public BattleVoiceOption[] m_options;
    public List<BattleCharacterData> m_cardDataList;
    public BattleCharacterData m_lastVocalCharData;
    public float[] m_nextPlayableTime;
    public BattleVoiceOption m_lastPlayVoice;
    public List<Torappu.CharWord.VoiceQuery> m_randomVoiceCache;
    public bool m_encounterFirstEnemyFlag;
    public bool m_playPlaceVoiceForPredefined;
    public DefaultGamePlugin m_plugin;

    public DefaultGamePlugin plugin
    {
        [Rva(0x13bbc10)] [Visual] get { return default; }
    }
    [Rva(0x13b8fd0)] [Visual] public void OnGameReset(BattleController controller) { }
    [Rva(0x13b93d0)] [Visual] public void OnGameStart() { }
    [Rva(0x13b8b60)] [Visual] public void OnGameInit(LevelData.Options levelOptions) { }
    [Rva(0x13b8f60)] [Visual] public void OnGameReady() { }
    [Rva(0x13b8ee0)] [Visual] public void OnGameOver(BattleController.GameResult result) { }
    [Rva(0x13b9e90)] [Visual] public void _OnPreviewCursorSpawn(object arg) { }
    [Rva(0x13ba8c0)] [Visual] public void _OnUnitBorn(object arg) { }
    [Rva(0x13ba3a0)] [Visual] public void _OnSkillBeginBeforeStart(object arg) { }
    [Rva(0x13ba4b0)] [Visual] public void _OnSkillCasted(object arg) { }
    [Rva(0x13baaf0)] [Visual] public void _PlaySkillVoice(BasicSkill skill, bool early) { }
    [Rva(0x13ba5c0)] [Visual] public void _OnTileClicked(object arg) { }
    [Rva(0x13b9ce0)] [Visual] public void _OnCharacterAtkOrCbt(object arg) { }
    [Rva(0x13b9b70)] [Visual] public void _OnActivateInternalHiddenCard(object arg) { }
    [Rva(0x13b95e0)] [Visual] public bool _CheckDisableBattleStartVoice() { return default; }
    [Rva(0x13bad30)] [Visual] public Torappu.CharWord.VoiceManager.PlayResult _PlayVoice(BattleVoiceOption.BattleVoiceType voiceType) { return default; }
    [Rva(0x13bae80)] [Visual] public Torappu.CharWord.VoiceManager.PlayResult _PlayVoice(BattleVoiceOption.BattleVoiceType voiceType, Torappu.CharWord.VoiceQuery vqOrEmpty, MapLayer mapLayer) { return default; }
    [Rva(0x13b96d0)] [Visual] public int _FindCardDataIndex(string charIdOrNull) { return default; }
    [Rva(0x13b9810)] [Visual] public BattleCharacterData _FindCardData(string charIdOrNull) { return default; }
    [Rva(0x13bb7c0)] [Visual] public void _RefreshCardDataList() { }
    [Rva(0x13b98e0)] [Visual] public List<Torappu.CharWord.VoiceQuery> _LoadRandomVoiceList() { return default; }
    [Rva(0x13b9470)] [Visual] public void _AttachPlugin() { }
    [Rva(0x13bba90)] [Visual] public VoicePlayer() { }
    static VoicePlayer() { } // .cctor 0x13bb990: static data is imported from original memory

    public partial class DefaultGamePlugin {
    } // Empty shell: not translated
}
