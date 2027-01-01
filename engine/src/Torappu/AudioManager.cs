using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AudioManager : PersistentSingleton<AudioManager>, ISingletonNotAutoCreate
{
    public static long s_channelConfigScopeSerial;
    public long m_activeChannelConfigScopeId;
    public Torappu.Audio.AudioChannelScopeConfig m_activeChannelConfigScope;
    public const string SNAPSHOT_DEFAULT = "Default";
    public const string CHANNEL_MUSIC = "MUSIC";
    public const string CHANNEL_AUTO = "AUTO_";
    public static Vector3 DEFAULT_LISTENER_POS;
    public static Quaternion DEFAULT_LISTENER_ROT;
    public UnityEngine.Events.UnityEvent<bool> m_onFocusChange;
    public static string[] s_singleSnapshot;
    public static float[] s_singleWeight;
    public Torappu.Audio.AudioOptions m_audioOptions;
    public GameObject m_audioSourcesHolder;
    public Component m_listener;
    public OverrideStack<ValueTuple<Vector3, Quaternion>> m_listenerPoseStack;
    public ValueTuple<Vector3, Quaternion> m_listenerPoseCurrent;
    public int m_listenerInstId;
    public Torappu.ObjectPool.ObjectPool<Torappu.Audio.AudioChannel> m_channelPool;
    public Dictionary<string, Torappu.Audio.AudioChannel> m_channels;
    public int m_allocatedChannelID;
    public List<Torappu.Audio.AudioChannel> m_tempChannelsToRemove;
    public HashSet<Torappu.Audio.AudioChannelEffect> m_channelEffects;
    public float m_musicVolume;
    public float m_fxVolume;
    public float m_voiceVolume;
    public SnapshotParam m_currentSnapshotParam;
    public Torappu.Audio.AudioChannelEffect m_muteChannelEffect;
    public bool m_isMuteAudio;
    public Torappu.Audio.Engine.AudioEngine m_engine;
    public Torappu.Audio.Engine.AudioAssetRefCollection m_assetsCache;

    public static float musicVolume
    {
        [Rva(0x19c5210)] [Visual] get { return default; }
        [Rva(0x19c5940)] [Visual] set { }
    }
    public static float fxVolume
    {
        [Rva(0x19c50a0)] [Visual] get { return default; }
        [Rva(0x19c5890)] [Visual] set { }
    }
    public static float voiceVolume
    {
        [Rva(0x19c5310)] [Visual] get { return default; }
        [Rva(0x19c59f0)] [Visual] set { }
    }
    public static SnapshotParam currentSnapshotParam
    {
        [Rva(0x19c5010)] [Visual] get { return default; }
    }
    public List<IRefCountedPoolItem> inspectAudioAssets
    {
        [Rva(0x19c51a0)] [Visual] get { return default; }
    }
    public UnityEngine.Events.UnityEvent<bool> OnFocusChange
    {
        [Rva(0x19c4d10)] [Visual] get { return default; }
    }
    public Torappu.ObjectPool.ObjectPool<Torappu.Audio.AudioChannel> channelPool
    {
        [Rva(0x19c4f10)] [Visual] get { return default; }
    }
    public Dictionary<string, Torappu.Audio.AudioChannel> channels
    {
        [Rva(0x19c4f90)] [Visual] get { return default; }
    }
    public float _musicVolume
    {
        [Rva(0x19c4e10)] [Visual] get { return default; }
        [Rva(0x19c55f0)] [Visual] set { }
    }
    public float _fxVolume
    {
        [Rva(0x19c4d90)] [Visual] get { return default; }
        [Rva(0x19c54a0)] [Visual] set { }
    }
    public float _voiceVolume
    {
        [Rva(0x19c4e90)] [Visual] get { return default; }
        [Rva(0x19c5740)] [Visual] set { }
    }
    public bool IsMuteAudio
    {
        [Rva(0x19c4c90)] [Visual] get { return default; }
        [Rva(0x19c5410)] [Visual] set { }
    }
    [Rva(0x19bd800)] [Visual] public static Torappu.Audio.AudioChannelConfigScope BeginChannelConfigScope(Torappu.Audio.AudioChannelScopeConfig config) { return default; }
    [Rva(0x19c19b0)] [Visual] public Torappu.Audio.AudioChannelConfigScope _BeginChannelConfigScope(Torappu.Audio.AudioChannelScopeConfig config) { return default; }
    [Rva(0x19bd700)] [Visual] public void AudioChannelConfigScopeOnly_ExitChannelConfigScope(long scopeId) { }
    [Rva(0x19c4550)] [Visual] public void _TryApplyScopedChannelConfig(Torappu.Audio.AudioChannel targetChannel) { }
    [Rva(0x19be760)] [Visual] public void OnApplicationFocus(bool hasFocus) { }
    [Rva(0x19be4a0)] [Visual] public static void Init() { }
    [Rva(0x19c0790)] [Visual] public static void StopGroupMusicWithFade(string channelName, AudioFadeParam audioFadeParam) { }
    [Rva(0x19bdf00)] [Visual] public static Torappu.Audio.AudioChannel GetChannel(string channelName) { return default; }
    [Rva(0x19be410)] [Visual] public static Torappu.Audio.AudioChannel GetMusicChannel() { return default; }
    [Rva(0x19c06c0)] [Visual] public static void StopChannel(string channelName, float fadeDuration) { }
    [Rva(0x19c0a20)] [Visual] public static void StopMusic(float fadeDuration) { }
    [Rva(0x19c0cb0)] [Visual] public static void TransitionToDefaultSnapshot(float duration, float delay) { }
    [Rva(0x19c10e0)] [Visual] public static bool TransitionToSnapshot(string snapshot, float duration, float delay) { return default; }
    [Rva(0x19be050)] [Visual] public static bool GetListenerPosition(out Vector3 worldPosition, out Quaternion worldRotation) { worldPosition = default; worldRotation = default; return default; }
    [Rva(0x19c03a0)] [Visual] public static void SetListenerPosition(Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19be5d0)] [Visual] public static void ModifyListenerPosition(int modifier, Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19c0120)] [Visual] public static void ResetListenerPosition(int modifier) { }
    [Rva(0x19be530)] [Visual] public static bool IsAudioChannelActive(string channelName) { return default; }
    [Rva(0x19bd510)] [Visual] public static void ApplyChannelEffect(Torappu.Audio.AudioChannelEffect channelEffect) { }
    [Rva(0x19c0000)] [Visual] public static void RemoveChannelEffect(Torappu.Audio.AudioChannelEffect channelEffect) { }
    [Rva(0x19bdc40)] [Visual] public static void ClearAllChannelEffects() { }
    [Rva(0x19bdd50)] [Visual] public static Torappu.Audio.AudioChannelEffect GenerateMuteAudioChannelEffect() { return default; }
    [Rva(0x19c2330)] [Visual] public void _Init() { }
    [Rva(0x19c26e0)] [Visual] public void _OnNoBGMWhenHideSettingChange(Torappu.Setting.SettingConstVars.SettingType type) { }
    [Rva(0x19c1d80)] [Visual] public Torappu.Audio.AudioChannel _CreateChannel() { return default; }
    [Rva(0x19c4190)] [Visual] public void _StopMusicWithFade(string channelName, AudioFadeParam audioFadeParam) { }
    [Rva(0x19c1fe0)] [Visual] public bool _GetListenerPosition(out Vector3 position, out Quaternion rotation) { position = default; rotation = default; return default; }
    [Rva(0x19c3bc0)] [Visual] public void _SetListenerPosition(Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19c3a30)] [Visual] public void _SetListenerPosition(int owner, Vector3 worldPosition, Quaternion worldRotation) { }
    [Rva(0x19c38a0)] [Visual] public void _ResetListenerPosition(int owner) { }
    [Rva(0x19c4330)] [Visual] public void _SyncListenerPositionAfterModification() { }
    [Rva(0x19c35c0)] [Visual] public void _RecycleChannel(Torappu.Audio.AudioChannel channel) { }
    [Rva(0x19c18b0)] [Visual] public void _ApplyChannelEffect(Torappu.Audio.AudioChannelEffect channelEffect) { }
    [Rva(0x19c3670)] [Visual] public void _RemoveChannelEffect(Torappu.Audio.AudioChannelEffect channelEffect) { }
    [Rva(0x19c4610)] [Visual] public void _UpdateChannelEffects() { }
    [Rva(0x19c3c90)] [Visual] public void _SetVolumeAndGlobalChannelEffects(Torappu.Audio.AudioChannel targetChannel, float volume) { }
    [Rva(0x19c1bb0)] [Visual] public void _ClearAllChannelEffects() { }
    [Rva(0x19c2660)] [Visual] public void _OnAudioOptionsChanged() { }
    [Rva(0x19c25d0)] [Visual] public void _OnAudioConfigChanged(bool isDeviceChanged) { }
    [Rva(0x19c27e0)] [Visual] public void _OnSettingChange(Torappu.Setting.SettingConstVars.SettingType type) { }
    [Rva(0x19beb30)] [Visual] public override void OnInit() { }
    [Rva(0x19c14f0)] [Visual] public void Update() { }
    [Rva(0x19c2150)] [Visual] public void _InitEngine() { }
    [Rva(0x19bf370)] [Visual] public static void OnReloadBanks() { }
    [Rva(0x19be2b0)] [Visual] public static float GetMixerParam(string name, float defaultVal) { return default; }
    [Rva(0x19c0580)] [Visual] public static void SetMixerParam(string name, float value) { }
    [Rva(0x19bfbc0)] [Visual] public static Torappu.Audio.AudioChannel PlayVoice(string voicePath, AudioPlayOption playOptions) { return default; }
    [Rva(0x19bf4e0)] [Visual] public static Torappu.Audio.AudioChannel PlayMusicForAVG(string intro, string loop, AudioPlayOption playOptions) { return default; }
    [Rva(0x19bf960)] [Visual] public static Torappu.Audio.AudioChannel PlaySoundForAVG(string asset, bool loop, AudioPlayOption playOptions) { return default; }
    [Visual] public static Torappu.Audio.AudioChannel PlayAudio<TParam>(TParam audioParam, AudioPlayOption options) where TParam : Torappu.Audio.Engine.IPlayAudioParam { return default; }
    [Visual] public Torappu.Audio.AudioChannel _PlayAudio<TParam>(TParam audioParam, AudioPlayOption options) where TParam : Torappu.Audio.Engine.IPlayAudioParam { return default; }
    [Rva(0x19bf740)] [Visual] public static Torappu.Audio.AudioChannel PlayMusicWithSyncChannel(Torappu.Audio.Engine.MusicParam audioParam, AudioPlayOption options, AudioFadeParam audioFadeParam, string channelNameToSync) { return default; }
    [Rva(0x19c2dd0)] [Visual] public Torappu.Audio.AudioChannel _PlayMusicWithSyncChannel(Torappu.Audio.Engine.MusicParam audioParam, AudioPlayOption options, AudioFadeParam audioFadeParam, string channelNameToSync) { return default; }
    [Rva(0x19c0ee0)] [Visual] public static bool TransitionToSnapshot(string[] snapshots, float[] weights, float duration, float delay) { return default; }
    [Rva(0x19c1280)] [Visual] public static IEnumerator UnloadAll(float duration, EaseFunctions.Interpolator.EaseType easeType) { return default; }
    [Rva(0x19c3ea0)] [Visual] public IEnumerator _StopAllChannels(float duration, EaseFunctions.Interpolator.EaseType easeType) { return default; }
    [Visual] public static void PreloadAudio<TParam>(TParam param) where TParam : Torappu.Audio.Engine.IPlayAudioParam { }
    [Rva(0x19bfe00)] [Visual] public static void PreloadVoice(string voicePath, string persistTag) { }
    [Visual] public void _PreloadAudio<TParam>(TParam param) where TParam : Torappu.Audio.Engine.IPlayAudioParam { }
    [Rva(0x19c1350)] [Visual] public static void UnloadPreloadedAudios(string persistTag) { }
    [Rva(0x19c0b80)] [Visual] public static void StopPreloadedAudios(string persistTag) { }
    [Rva(0x19c1e60)] [Visual] public Torappu.Audio.Engine.AudioAssetRefCollection _EnsureAudioAssetsRefCache(string persistTag) { return default; }
    [Rva(0x19c3fa0)] [Visual] public void _StopChannelsWithAssets(Torappu.Audio.Engine.AudioAssetRefCollection assetsRef) { }
    [Rva(0x19c4a50)] [Visual] public AudioManager() { }
    static AudioManager() { } // .cctor 0x19c4940: static data is imported from original memory

    public partial struct AudioFadeParam
    {
        public static AudioFadeParam EMPTY;
        public static AudioFadeParam LINEAR_PARAM;
        public EaseFunctions.Interpolator.EaseType fadeinEaseType;
        public float fadeinDuration;
        public EaseFunctions.Interpolator.EaseType fadeoutEaseType;
        public float fadeoutDuration;

        [Rva(0x19bd3e0)] public void SetCommonDuration(float duration) { throw new NoImpl(0x19bd3e0); }
        static AudioFadeParam() { } // .cctor 0x19bd480: static data is imported from original memory
    }

    public partial struct AudioPlayOption
    {
        public static AudioPlayOption DEFAULT;
        public static AudioPlayOption MUSIC_DEFAULT;
        public float volume;
        public float crossFadeDuration;
        public EaseFunctions.Interpolator.EaseType fadeEaseType;
        public float delay;
        public string channel;
        public bool forceReplay;
        public ValueBundle userData;
        public Torappu.Audio.Engine.AudioSpatialParams spatial;

        [Rva(0x19c5aa0)] public void SetCommonAudioParam(float volume, float crossFadeDuration, float delay, EaseFunctions.Interpolator.EaseType fadeEaseType) { throw new NoImpl(0x19c5aa0); }
        static AudioPlayOption() { } // .cctor 0x19c5bb0: static data is imported from original memory
    }

    public partial class SnapshotParam
    {
        public string[] snapshots;
        public float[] weights;

        public bool IsValid
        {
            [Rva(0x19d0470)] get { throw new NoImpl(0x19d0470); }
        }
        [Rva(0x52acc0)] public SnapshotParam() { }
    }
}
