using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act29SideManager : GlobalEnvSystem.EnvManager, IBuffSource
{
    public BuffData _portalTrapsActiveBuff;
    public string _enthuCamEff;
    public string _depressedCamEff;
    public const string m_none = "none";
    public const string m_enthusiasitc = "enthusiastic";
    public const string m_depressed = "depressed";
    public const string m_durationAudioBuffStr = "duration_audio_buff";
    public const string m_durationBossAudioBuffStr = "duration_boss_audio_buff";
    public const string m_durationPortalActiveStr = "duration_portal_active";
    public const string m_portalTrapActiveBuffName = "trap_portlexi[active]";
    public const string m_portlexiId = "trap_136_portlexi";
    public const string m_playExtraAudioStr = "play_extra_music";
    public PeriodicTimer m_switchTimer;
    public PeriodicTimer m_audioBuffDurationTimer;
    public PeriodicTimer m_portalTrapActiveTimer;
    public PeriodicTimer m_audioBuffDurationTimer_bossCtrl;
    public List<float> m_switchIntervalList;
    public List<AudioType> m_switchSideList;
    public int m_currentStage;
    public AudioType m_currentAudioType;
    public List<float> m_durationAudioBuff;
    public float m_durationPortalActive;
    public float m_durationBossAudioBuff;
    public List<Trap> m_portalTraps;
    public int m_currentActivePortalTrapIndex;
    public bool m_uiSignalTriggeredSkillManually;
    public bool m_isControlledByBoss;
    public bool m_isBossDead;
    public AudioType m_lastAudioType;
    public AudioType m_lastAudioTypeNormal;
    public Torappu.Battle.Effects.CameraEffect m_enthEff;
    public Torappu.Battle.Effects.CameraEffect m_depEff;
    public Act29sideAudioController m_audioController;

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x7b7930)] get { throw new NoImpl(0x7b7930); }
    }
    public AudioType currentAudioType
    {
        [Rva(0x7b7810)] get { return m_currentAudioType; }
    }
    public float audioBuffRamainingTime
    {
        [Rva(0x7b7530)] get { throw new NoImpl(0x7b7530); }
    }
    public float audioTypeRamainingTime
    {
        [Rva(0x7b75f0)] get { throw new NoImpl(0x7b75f0); }
    }
    public int currentStage
    {
        [Rva(0x7b7870)] get { return m_currentStage; }
    }
    public bool isControlledByBoss
    {
        [Rva(0x7b7c70)] get { return m_isControlledByBoss; }
    }
    public List<float> switchIntervalList
    {
        [Rva(0x7b7cd0)] get { return m_switchIntervalList; }
    }
    public List<float> durationAudioBuff
    {
        [Rva(0x7b78d0)] get { return m_durationAudioBuff; }
    }
    public List<AudioType> switchSideList
    {
        [Rva(0x7b7d30)] get { return m_switchSideList; }
    }
    public bool uiSignalTriggeredSkillManually
    {
        [Rva(0x7b7d90)] get { return m_uiSignalTriggeredSkillManually; }
        [Rva(0x7b7df0)] set { m_uiSignalTriggeredSkillManually = value; }
    }
    public bool isBossDead
    {
        [Rva(0x7b7c10)] get { return m_isBossDead; }
    }
    public float bossAudioBuffTime
    {
        [Rva(0x7b77b0)] get { return m_durationBossAudioBuff; }
    }
    public float bossAudioBuffProgress
    {
        [Rva(0x7b76c0)] get { throw new NoImpl(0x7b76c0); }
    }
    [Rva(0x7b5750)] public override void Init(GlobalEnvSystem owner) { throw new NoImpl(0x7b5750); }
    [Rva(0x7b5db0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x7b5db0); }
    [Rva(0x7b56b0)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x7b56b0); }
    [Rva(0x7b65a0)] public void RegisterPortalTraps(Trap trap) { throw new NoImpl(0x7b65a0); }
    [Rva(0x7b6990)] public void SwitchAudioTypeManually() { throw new NoImpl(0x7b6990); }
    [Rva(0x7b6640)] public void SwitchAudioByBoss(AudioType audioType, float audioBuffDuration, bool firstTime, bool toOpposite) { throw new NoImpl(0x7b6640); }
    [Rva(0x7b5bb0)] public void MuteAll() { throw new NoImpl(0x7b5bb0); }
    [Rva(0x7b5d30)] public void OnDestroy() { throw new NoImpl(0x7b5d30); }
    [Rva(0x7b6d60)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x7b6d60); }
    [Rva(0x7b6ce0)] public void _OnGameStart(object arg) { throw new NoImpl(0x7b6ce0); }
    [Rva(0x7b6c50)] public void _OnGameOver(object arg) { throw new NoImpl(0x7b6c50); }
    [Rva(0x7b6ed0)] public void _ProcessBlackboard() { throw new NoImpl(0x7b6ed0); }
    [Rva(0x7b6bc0)] public AudioType _NextSwitchSide(int currentStage) { throw new NoImpl(0x7b6bc0); }
    [Rva(0x7b7320)] public void _ResetSwitchTimer(int currentStage) { throw new NoImpl(0x7b7320); }
    [Rva(0x7b7210)] public void _ResetAudioBuffDurationTimer(int currentStage) { throw new NoImpl(0x7b7210); }
    [Rva(0x7b6a40)] public void _ActiveProperPortalTrap() { throw new NoImpl(0x7b6a40); }
    [Rva(0x7b7430)] public Act29SideManager() { throw new NoImpl(0x7b7430); }

    public enum AudioType
    {
        None = 0,
        Enthusiastic = 1,
        Depressed = 2,
    }

    public partial class Act29sideAudioController : IBattleBGMModule, IDisposable
    {
        public const int EXPECTED_BANK_NUM = 3;
        public const int NORMAL_BANK_ID = 0;
        public const int DEPRESSED_BANK_ID = 1;
        public const int ENTHU_BANK_ID = 2;
        public string m_normalBankName;
        public string m_depressedBankName;
        public string m_enthuBankName;
        public bool m_playExtraMusic;
        public Torappu.UI.UIMusicDuckingHelper m_depressedDuckingHelper;
        public Torappu.UI.UIMusicDuckingHelper m_enthuDuckingHelper;
        public Torappu.Audio.AudioMusicGroupHandler m_depressedMusicGroupHandler;
        public Torappu.Audio.AudioMusicGroupHandler m_enthuMusicGroupHandler;
        public AudioType m_currentAudioType;

        public bool isValid
        {
            [Rva(0x7b8a80)] get { return m_playExtraMusic; }
            [Rva(0x7b8b40)] set { m_playExtraMusic = value; }
        }
        public BattleBGMLevel level
        {
            [Rva(0x7b8ae0)] get { throw new NoImpl(0x7b8ae0); }
        }
        [Rva(0x7b7ee0)] public void Init(Blackboard blackboard) { throw new NoImpl(0x7b7ee0); }
        [Rva(0x7b8660)] public void PlayAudio(AudioType type) { throw new NoImpl(0x7b8660); }
        [Rva(0x7b8250)] public void MuteAllExtraAudio(bool isStoppedByModule) { throw new NoImpl(0x7b8250); }
        [Rva(0x7b8460)] public void OnMute(BattleBGMManager.BattleBGMInfo bgmInfo) { throw new NoImpl(0x7b8460); }
        [Rva(0x7b85c0)] public void OnResume(BattleBGMManager.BattleBGMInfo bgmInfo) { throw new NoImpl(0x7b85c0); }
        [Rva(0x7b83e0)] public void OnInterrupt(BattleBGMManager.BattleBGMInfo bgmInfo) { throw new NoImpl(0x7b83e0); }
        [Rva(0x7b7e60)] public void Dispose() { throw new NoImpl(0x7b7e60); }
        [Rva(0x7b89b0)] public Act29sideAudioController() { throw new NoImpl(0x7b89b0); }
    }
}
