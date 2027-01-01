using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Config;

public partial class DynamicConfig : Singleton<DynamicConfig>
{
    public InternalConfig m_config;

    public bool disableLuaTick
    {
        [Rva(0x3f0fee0)] get { throw new NoImpl(0x3f0fee0); }
    }
    public bool disableMinorAlert
    {
        [Rva(0x3f0ff50)] get { throw new NoImpl(0x3f0ff50); }
    }
    public bool disableAutoReplayCleanup
    {
        [Rva(0x3f0fd90)] get { throw new NoImpl(0x3f0fd90); }
    }
    public bool defaultServiceLicenseSelect
    {
        [Rva(0x3f0fd20)] get { throw new NoImpl(0x3f0fd20); }
    }
    public bool defaultRegisterPolicySelect
    {
        [Rva(0x3f0fcb0)] get { throw new NoImpl(0x3f0fcb0); }
    }
    public bool enableDelayUpdateTileForEnemy
    {
        [Rva(0x3f101f0)] get { return m_config.enableDelayUpdateTileForEnemy; }
    }
    public bool alertIfLuaValidationFailed
    {
        [Rva(0x3f0fb60)] get { throw new NoImpl(0x3f0fb60); }
    }
    public bool exitGameIfLuaValidationFailed
    {
        [Rva(0x3f10810)] get { throw new NoImpl(0x3f10810); }
    }
    public bool enableLicenseUpdate
    {
        [Rva(0x3f103b0)] get { throw new NoImpl(0x3f103b0); }
    }
    public bool enableListPool
    {
        [Rva(0x3f10420)] get { return m_config.enableListPool; }
    }
    public bool preloadAudioFromBuff
    {
        [Rva(0x3f109d0)] get { throw new NoImpl(0x3f109d0); }
    }
    public bool preloadAudioFromEnvManager
    {
        [Rva(0x3f10ab0)] get { throw new NoImpl(0x3f10ab0); }
    }
    public bool preloadAudioFromEffect
    {
        [Rva(0x3f10a40)] get { throw new NoImpl(0x3f10a40); }
    }
    public bool enableBattleLua
    {
        [Rva(0x3f10110)] get { throw new NoImpl(0x3f10110); }
    }
    public int preloadBuffEffectExtraDepth
    {
        [Rva(0x3f10b20)] get { throw new NoImpl(0x3f10b20); }
    }
    public bool exitGameIfTableValidationFailed
    {
        [Rva(0x3f10880)] get { throw new NoImpl(0x3f10880); }
    }
    public bool enableSkipIdentityVerify
    {
        [Rva(0x3f10650)] get { throw new NoImpl(0x3f10650); }
    }
    public bool enableLoginIdentityVerify
    {
        [Rva(0x3f10490)] get { throw new NoImpl(0x3f10490); }
    }
    public bool keepGuestWhenClearCache
    {
        [Rva(0x3f108f0)] get { throw new NoImpl(0x3f108f0); }
    }
    public bool enableTwoStepIdentityVerify
    {
        [Rva(0x3f106c0)] get { throw new NoImpl(0x3f106c0); }
    }
    public bool enableHgsdkPing
    {
        [Rva(0x3f10340)] get { throw new NoImpl(0x3f10340); }
    }
    public bool enableHgsdkPingInBattle
    {
        [Rva(0x3f102d0)] get { throw new NoImpl(0x3f102d0); }
    }
    public int defaultPingIntervalIfFailed
    {
        [Rva(0x3f0fc40)] get { throw new NoImpl(0x3f0fc40); }
    }
    public bool enablePreloadSpineAudioEvent
    {
        [Rva(0x3f105e0)] get { throw new NoImpl(0x3f105e0); }
    }
    public bool enableBackPress
    {
        [Rva(0x3f100a0)] get { throw new NoImpl(0x3f100a0); }
    }
    public bool useRecycleToFinishScheduler
    {
        [Rva(0x3f10b90)] get { return m_config.useRecycleToFinishScheduler; }
    }
    public bool enableAppetizer
    {
        [Rva(0x3f10030)] get { throw new NoImpl(0x3f10030); }
    }
    public bool webViewUseInstCenter
    {
        [Rva(0x3f10c00)] get { throw new NoImpl(0x3f10c00); }
    }
    public bool enableUndeterDirtyFix
    {
        [Rva(0x3f107a0)] get { return m_config.enableUndeterDirtyFix; }
    }
    public bool enableGachaAudioPreload
    {
        [Rva(0x3f10260)] get { throw new NoImpl(0x3f10260); }
    }
    public bool enableBuildingReflection
    {
        [Rva(0x3f10180)] get { throw new NoImpl(0x3f10180); }
    }
    public bool enableLoginoutRequest
    {
        [Rva(0x3f10500)] get { throw new NoImpl(0x3f10500); }
    }
    public bool enableUIDelayUnload
    {
        [Rva(0x3f10730)] get { throw new NoImpl(0x3f10730); }
    }
    public bool enableManyUIUUA
    {
        [Rva(0x3f10570)] get { throw new NoImpl(0x3f10570); }
    }
    public int minSyncStatusInterval
    {
        [Rva(0x3f10960)] get { throw new NoImpl(0x3f10960); }
    }
    public bool alwaysMoveNextWhenPause
    {
        [Rva(0x3f0fbd0)] get { return m_config.alwaysMoveNextWhenPause; }
    }
    public bool dynIllustStartClearBGM
    {
        [Rva(0x3f0ffc0)] get { throw new NoImpl(0x3f0ffc0); }
    }
    public bool disableIllustStencil
    {
        [Rva(0x3f0fe70)] get { throw new NoImpl(0x3f0fe70); }
    }
    public bool disableFlatDB
    {
        [Rva(0x3f0fe00)] get { throw new NoImpl(0x3f0fe00); }
    }
    [Rva(0x3f0f670)] public bool Load() { throw new NoImpl(0x3f0f670); }
    [Rva(0x3f0fa60)] public DynamicConfig() { throw new NoImpl(0x3f0fa60); }

    public partial class InternalConfig
    {
        public bool disableLuaTick;
        public bool disableMinorAlert;
        public bool disableAutoReplayCleanup;
        public bool defaultServiceLicenseSelect;
        public bool defaultRegisterPolicySelect;
        public bool enableDelayUpdateTileForEnemy;
        public bool alertIfLuaValidationFailed;
        public bool exitGameIfLuaValidationFailed;
        public bool enableLicenseUpdate;
        public bool enableListPool;
        public bool preloadAudioFromBuff;
        public bool preloadAudioFromEffect;
        public bool preloadAudioFromEnvManager;
        public bool enableBattleLua;
        public int preloadBuffEffectExtraDepth;
        public bool exitGameIfTableValidationFailed;
        public bool enableSkipIdentityVerify;
        public bool enableLoginIdentityVerify;
        public bool keepGuestWhenClearCache;
        public bool enableTwoStepIdentityVerify;
        public bool enableHgsdkPing;
        public bool enableHgsdkPingInBattle;
        public int defaultPingIntervalIfFailed;
        public bool enablePreloadSpineAudioEvent;
        public bool enableBackPress;
        public bool useRecycleToFinishScheduler;
        public bool enableAppetizer;
        public bool webViewUseInstCenter;
        public bool enableUndeterDirtyFix;
        public bool enableGachaAudioPreload;
        public bool enableBuildingReflection;
        public bool enableLoginoutRequest;
        public bool enableUIDelayUnload;
        public bool enableManyUIUUA;
        public int minSyncStatusInterval;
        public bool alwaysMoveNextWhenPause;
        public bool dynIllustStartClearBGM;
        public bool disableIllustStencil;
        public bool disableFlatDB;

        [Rva(0x3f13070)] public InternalConfig() { throw new NoImpl(0x3f13070); }
    }
}
