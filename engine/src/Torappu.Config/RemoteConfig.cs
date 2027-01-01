using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Config;

public partial class RemoteConfig : SingletonDynGameConfig<RemoteConfig, RemoteConfig.InternalConfig>
{
    public const string NAME = "remote_config";

    public bool isAuditMode
    {
        [Rva(0x6b0f4f0)] get { return data.isAuditMode; }
    }
    public bool enableDBCheck
    {
        [Rva(0x6b0e670)] get { throw new NoImpl(0x6b0e670); }
    }
    public bool enableLuaPlayerData
    {
        [Rva(0x6b0ec70)] get { throw new NoImpl(0x6b0ec70); }
    }
    public bool enableGameBI
    {
        [Rva(0x6b0e8f0)] get { throw new NoImpl(0x6b0e8f0); }
    }
    public bool enableHGSDKPollingConfirm
    {
        [Rva(0x6b0e970)] get { throw new NoImpl(0x6b0e970); }
    }
    public string inlandAgeTips
    {
        [Rva(0x6b0f470)] get { throw new NoImpl(0x6b0f470); }
    }
    public bool enableFastPlayerDelta
    {
        [Rva(0x6b0e7f0)] get { throw new NoImpl(0x6b0e7f0); }
    }
    public bool haltIfHotUpdateUnzipError
    {
        [Rva(0x6b0f2f0)] get { throw new NoImpl(0x6b0f2f0); }
    }
    public bool enableHotUpdateLargePack
    {
        [Rva(0x6b0ea70)] get { throw new NoImpl(0x6b0ea70); }
    }
    public bool enableHotUpdateLog
    {
        [Rva(0x6b0eaf0)] get { throw new NoImpl(0x6b0eaf0); }
    }
    public bool enableIAPProdCheck
    {
        [Rva(0x6b0eb70)] get { throw new NoImpl(0x6b0eb70); }
    }
    public bool disableGuest
    {
        [Rva(0x6b0def0)] get { throw new NoImpl(0x6b0def0); }
    }
    public bool enableNetCheck
    {
        [Rva(0x6b0edf0)] get { throw new NoImpl(0x6b0edf0); }
    }
    public bool announceUseWeb
    {
        [Rva(0x6b0dbf0)] get { throw new NoImpl(0x6b0dbf0); }
    }
    public bool disableBuffTemplateDB
    {
        [Rva(0x6b0ddf0)] get { return data.disableBsonBuffTemplate; }
    }
    public int HGDownload
    {
        [Rva(0x6b0db70)] get { throw new NoImpl(0x6b0db70); }
    }
    public bool enableAsyncResCheck
    {
        [Rva(0x6b0e270)] get { throw new NoImpl(0x6b0e270); }
    }
    public int effectPreloadStripBound
    {
        [Rva(0x6b0e070)] get { throw new NoImpl(0x6b0e070); }
    }
    public bool disableGatherEffect
    {
        [Rva(0x6b0de70)] get { throw new NoImpl(0x6b0de70); }
    }
    public bool enableBattleAnimationLazyLoad
    {
        [Rva(0x6b0e2f0)] get { throw new NoImpl(0x6b0e2f0); }
    }
    public bool enableBattleDeckHiddenReason
    {
        [Rva(0x6b0e3f0)] get { return data.enableBattleDeckHiddenReason; }
    }
    public bool enableNativeLicense
    {
        [Rva(0x6b0ed70)] get { throw new NoImpl(0x6b0ed70); }
    }
    public bool enableHGString
    {
        [Rva(0x6b0e9f0)] get { return data.enableHGString; }
    }
    public bool enableFastBattleFinish
    {
        [Rva(0x6b0e770)] get { throw new NoImpl(0x6b0e770); }
    }
    public int fastAddPages
    {
        [Rva(0x6b0f1f0)] get { throw new NoImpl(0x6b0f1f0); }
    }
    public int fastBattleFinish
    {
        [Rva(0x6b0f270)] get { throw new NoImpl(0x6b0f270); }
    }
    public bool enableCrossAppShare
    {
        [Rva(0x6b0e5f0)] get { throw new NoImpl(0x6b0e5f0); }
    }
    public bool enableFriendQRCode
    {
        [Rva(0x6b0e870)] get { throw new NoImpl(0x6b0e870); }
    }
    public bool enablePoolRelease
    {
        [Rva(0x6b0ef70)] get { throw new NoImpl(0x6b0ef70); }
    }
    public bool enableSpineAnimatorBatchUpdater
    {
        [Rva(0x6b0f170)] get { throw new NoImpl(0x6b0f170); }
    }
    public int margueeType
    {
        [Rva(0x6b0f5f0)] get { throw new NoImpl(0x6b0f5f0); }
    }
    public bool renderInvisibleSpine
    {
        [Rva(0x6b0f6f0)] get { throw new NoImpl(0x6b0f6f0); }
    }
    public bool renderMultiPlayerInvisibleSpine
    {
        [Rva(0x6b0f770)] get { throw new NoImpl(0x6b0f770); }
    }
    public bool spineTickInAdditionalFrame
    {
        [Rva(0x6b0f8f0)] get { throw new NoImpl(0x6b0f8f0); }
    }
    public int visibilityColliderBallRadius
    {
        [Rva(0x6b0f9f0)] get { throw new NoImpl(0x6b0f9f0); }
    }
    public bool dontLoadSkinBeforeGameLoaded
    {
        [Rva(0x6b0dff0)] get { throw new NoImpl(0x6b0dff0); }
    }
    public bool disableAdaptiveDynIllust
    {
        [Rva(0x6b0dd70)] get { throw new NoImpl(0x6b0dd70); }
    }
    public bool showRecordNumber
    {
        [Rva(0x6b0f7f0)] get { throw new NoImpl(0x6b0f7f0); }
    }
    public string recordNumber
    {
        [Rva(0x6b0f670)] get { throw new NoImpl(0x6b0f670); }
    }
    public string beianUrl
    {
        [Rva(0x6b0dcf0)] get { throw new NoImpl(0x6b0dcf0); }
    }
    public bool enableBattlePostprocessAA
    {
        [Rva(0x6b0e470)] get { throw new NoImpl(0x6b0e470); }
    }
    public bool enableACEService
    {
        [Rva(0x6b0e170)] get { throw new NoImpl(0x6b0e170); }
    }
    public bool enableACEData4
    {
        [Rva(0x6b0e0f0)] get { throw new NoImpl(0x6b0e0f0); }
    }
    public bool enableRoguelikeSeedMode
    {
        [Rva(0x6b0eff0)] get { throw new NoImpl(0x6b0eff0); }
    }
    public bool enableAVGReaderMode
    {
        [Rva(0x6b0e1f0)] get { throw new NoImpl(0x6b0e1f0); }
    }
    public bool enableParticleEffectManager
    {
        [Rva(0x6b0ee70)] get { throw new NoImpl(0x6b0ee70); }
    }
    public bool enableDynamicTree
    {
        [Rva(0x6b0e6f0)] get { return data.enableDynamicTree; }
    }
    public bool slowDownHudTick
    {
        [Rva(0x6b0f870)] get { throw new NoImpl(0x6b0f870); }
    }
    public int useMutliFormRate
    {
        [Rva(0x6b0f970)] get { throw new NoImpl(0x6b0f970); }
    }
    public bool enableCameraDownScale
    {
        [Rva(0x6b0e4f0)] get { throw new NoImpl(0x6b0e4f0); }
    }
    public bool enableCameraPreDepth
    {
        [Rva(0x6b0e570)] get { throw new NoImpl(0x6b0e570); }
    }
    public bool enableSceneSRPBatch
    {
        [Rva(0x6b0f070)] get { throw new NoImpl(0x6b0f070); }
    }
    public int battleCameraDownScaleRate
    {
        [Rva(0x6b0dc70)] get { throw new NoImpl(0x6b0dc70); }
    }
    public bool enableShaderZSTD
    {
        [Rva(0x6b0f0f0)] get { throw new NoImpl(0x6b0f0f0); }
    }
    public int il2cppLazyLoad
    {
        [Rva(0x6b0f370)] get { throw new NoImpl(0x6b0f370); }
    }
    public int il2cppMmap
    {
        [Rva(0x6b0f3f0)] get { throw new NoImpl(0x6b0f3f0); }
    }
    public int enablePaymentU1
    {
        [Rva(0x6b0eef0)] get { throw new NoImpl(0x6b0eef0); }
    }
    public bool enableMultiCurrency
    {
        [Rva(0x6b0ecf0)] get { throw new NoImpl(0x6b0ecf0); }
    }
    public bool loginDevInfo
    {
        [Rva(0x6b0f570)] get { throw new NoImpl(0x6b0f570); }
    }
    public bool enableLegacyCertValidate
    {
        [Rva(0x6b0ebf0)] get { throw new NoImpl(0x6b0ebf0); }
    }
    public bool enableBattleBatchTileUpdate
    {
        [Rva(0x6b0e370)] get { throw new NoImpl(0x6b0e370); }
    }
    public bool disableLongServiceSendGate
    {
        [Rva(0x6b0df70)] get { throw new NoImpl(0x6b0df70); }
    }
    [Rva(0x6b0daa0)] public RemoteConfig() { throw new NoImpl(0x6b0daa0); }
    [Rva(0x6b0d840)] public override string ConfigName() { throw new NoImpl(0x6b0d840); }
    [Rva(0x6b0d8b0)] public override bool DistinctChannel() { throw new NoImpl(0x6b0d8b0); }
    [Rva(0x6b0d910)] public override bool DistinctPlatform() { throw new NoImpl(0x6b0d910); }
    [Rva(0x6b0d970)] public bool SetResponse(string json) { throw new NoImpl(0x6b0d970); }

    public partial class InternalConfig
    {
        public bool isAuditMode;
        public bool enableDBCheck;
        public bool enableLuaPlayerData;
        public bool enableGameBI;
        public bool enableHGSDKPollingConfirm;
        public string inlandAgeTips;
        public bool playerDeltaV2;
        public bool haltIfHotUpdateUnzipError;
        public bool enableHotUpdateLargePack;
        public bool enableHotUpdateLog;
        public bool enableIAPProdCheck;
        public bool disableGuest;
        public bool enableNetCheck;
        public bool announceUseWeb;
        public bool disableBsonBuffTemplate;
        public int HGDownload_1;
        public int HGDownload_2;
        public bool enableAsyncResCheck;
        public int effectPreloadStripBound;
        public bool disableGatherEffect;
        public bool enableBattleAnimationLazyLoad;
        public bool enableNativeLicense;
        public bool enableBattleDeckHiddenReason;
        public bool enableHGString;
        public bool enableFastBattleFinish;
        public bool enableCrossAppShare;
        public bool enableFriendQRCode;
        public bool enablePoolRelease;
        public bool enableSpineAnimatorBatchUpdater;
        public int marqueeType;
        public bool renderInvisibleSpine;
        public bool renderMultiPlayerInvisibleSpine;
        public bool spineTickInAdditionalFrame;
        public int visibilityColliderBallRadius;
        public bool dontLoadSkinBeforeGameLoaded;
        public bool disableAdaptiveDynIllust;
        public bool showRecordNumber;
        public string recordNumber;
        public string beianUrl;
        public int fapv3;
        public int fastBattleFinish;
        public bool enableBattlePostprocessAA;
        public bool enableACEService;
        public bool enableACEData4;
        public bool enableRoguelikeSeedMode;
        public bool enableParticleEffectManager;
        public bool enableDynamicTree;
        public bool enableCameraDownScale;
        public bool enableCameraPreDepth;
        public bool enableSceneSRPBatch;
        public int battleCameraDownScaleRate;
        public bool slowDownHudTick;
        public bool useClipboardParams;
        public bool enableAVGReaderMode;
        public bool enableShaderZSTD;
        public int il2cppLazyLoad;
        public int il2cppMmap;
        public int useMultiFormRate;
        public int payu1;
        public bool multiCurrency;
        public bool loginDevInfo;
        public bool enableLegacyCertValidate;
        public bool enableBattleBatchTileUpdate;
        public bool disableLongServiceSendGate;

        [Rva(0x6b09740)] public InternalConfig() { throw new NoImpl(0x6b09740); }
    }
}
