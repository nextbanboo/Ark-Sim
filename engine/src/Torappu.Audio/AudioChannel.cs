using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Audio;

public partial class AudioChannel : Torappu.ObjectPool.IReusable, AudioChannelEffect.IChannel
{
    public const float DEFAULT_VOLUME_FACTOR_PROP = 1f;
    public const float DEFAULT_SPATIAL_BLEND_PROP = 1f;
    public Torappu.Audio.Engine.AudioPlayback m_playback;
    public Torappu.Audio.Engine.AudioEngine m_engine;
    public float m_currentBaseVolume;
    public float m_tweenStartVolume;
    public float m_tweenTargetVolume;
    public float m_tweenStartTime;
    public float m_tweenEndTime;
    public bool m_stopWhenTweenEnd;
    public EaseFunctions.Interpolator.EasingFunction m_easingFunction;
    public ValueBundle m_userData;
    public BitArray256 m_tags;
    public ChannelPropertyVariables m_propertyVars;
    public ChannelPropertyVariables.Callback m_spatialBlendCallback;
    public ChannelPropertyVariables.Callback m_volumeBlendCallback;
    public float m_volumeFactorProperty;
    public ContextCallback<string> onChannelRecycled;
    public AudioVolumeTweenBlender m_volumeTweenBlender;
    public float m_cacheVolumeBlenderValue;
    public Torappu.Audio.Engine.IAudioInfo audioInfo;
    public Torappu.Audio.Engine.AudioAsset loadedAsset;

    public float volume
    {
        [Rva(0x4317910)] [Visual] get { return default; }
        [Rva(0x4317b80)] [Visual] set { }
    }
    public string name
    {
        [Rva(0x4317740)] [Visual] get { return default; }
        [Rva(0x4317970)] [Visual] set { }
    }
    public float pitch
    {
        [Rva(0x43177d0)] [Visual] get { return default; }
        [Rva(0x4317a10)] [Visual] set { }
    }
    public Vector3 position
    {
        [Rva(0x4317860)] [Visual] get { return default; }
        [Rva(0x4317ab0)] [Visual] set { }
    }
    public bool isPlaying
    {
        [Rva(0x4317620)] [Visual] get { return default; }
    }
    public float length
    {
        [Rva(0x43176b0)] [Visual] get { return default; }
    }
    [Rva(0x43160b0)] [Visual] public string LogAudioMixer() { return default; }
    [Rva(0x4315ba0)] [Visual] public float GetCurrentTimePercent() { return default; }
    [Rva(0x4315ac0)] [Visual] public ChannelPlayStatus GetChannelPlayStatus() { return default; }
    [Rva(0x4315df0)] [Visual] public ValueBundle GetUserData() { return default; }
    [Rva(0x4316ba0)] [Visual] public void TweenVolume(float targetVolume, float duration, float delay, EaseFunctions.Interpolator.EaseType easeType) { }
    [Rva(0x43169c0)] [Visual] public void StopTweenVolume() { }
    [Rva(0x4316a20)] [Visual] public void Stop(float duration, EaseFunctions.Interpolator.EaseType easeType) { }
    [Rva(0x4317400)] [Visual] public void _UpdateVolumes() { }
    [Rva(0x4315e70)] [Visual] public void Init(Transform parent, Torappu.Audio.Engine.AudioEngine engine) { }
    [Rva(0x43161e0)] [Visual] public void OnAllocate() { }
    [Rva(0x4316280)] [Visual] public void OnRecycle() { }
    [Rva(0x4316ed0)] [Visual] public void _RecycleImpl() { }
    [Rva(0x4316c90)] [Visual] public void Update() { }
    [Rva(0x4316e00)] [Visual] public bool _GetVolumeBlenderValue() { return default; }
    [Visual] public void PlayAudio<TAudioParam>(TAudioParam param, Torappu.Audio.Engine.AudioAsset asset, float delay, ValueBundle userData, Torappu.Audio.Engine.AudioSpatialParams spatialPlay) where TAudioParam : Torappu.Audio.Engine.IPlayAudioParam { }
    [Rva(0x4316330)] [Visual] public void PlayMusicWithSyncStatus(Torappu.Audio.Engine.MusicParam param, Torappu.Audio.Engine.AudioAsset asset, ChannelPlayStatus channelPlayStatus, ValueBundle userData) { }
    [Rva(0x4317290)] [Visual] public void _Stop() { }
    [Rva(0x4316790)] [Visual] public void ScopeConfigOnly_SetVariables(ChannelPropertyVariables vars) { }
    [Rva(0x4317320)] [Visual] public void _UnlinkCurrentPropertyVariable() { }
    [Rva(0x43174c0)] [Visual] public void _VolumeBlendVariableCallbackDelegate(float volumeBlendFactor) { }
    [Rva(0x4315cc0)] [Visual] public string GetName() { return default; }
    [Rva(0x4315d70)] [Visual] public BitArray256 GetTags() { return default; }
    [Rva(0x4316700)] [Visual] public void ScopeConfigOnly_SetTags(BitArray256 tags) { }
    [Rva(0x4317210)] [Visual] public void _ResetBlenders() { }
    [Rva(0x4316670)] [Visual] public void PopulateAudioEffect(AudioChannelEffect channelEffect) { }
    [Rva(0x4316160)] [Visual] public void ManualRefreshVolumeTweenBlender() { }
    [Rva(0x4315a50)] [Visual] public void ClearAllEffect() { }
    [Rva(0x4317540)] [Visual] public AudioChannel() { }
}
