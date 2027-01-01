using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public partial class DOTweenSettings : ScriptableObject
{
    public const string AssetName = "DOTweenSettings";
    public const string AssetFullFilename = "DOTweenSettings.asset";
    public bool useSafeMode;
    public SafeModeOptions safeModeOptions;
    public float timeScale;
    public float unscaledTimeScale;
    public bool useSmoothDeltaTime;
    public float maxSmoothUnscaledTime;
    public DG.Tweening.Core.Enums.RewindCallbackMode rewindCallbackMode;
    public bool showUnityEditorReport;
    public LogBehaviour logBehaviour;
    public bool drawGizmos;
    public bool defaultRecyclable;
    public AutoPlay defaultAutoPlay;
    public UpdateType defaultUpdateType;
    public bool defaultTimeScaleIndependent;
    public Ease defaultEaseType;
    public float defaultEaseOvershootOrAmplitude;
    public float defaultEasePeriod;
    public bool defaultAutoKill;
    public LoopType defaultLoopType;
    public bool debugMode;
    public bool debugStoreTargetId;
    public bool showPreviewPanel;
    public SettingsLocation storeSettingsLocation;
    public ModulesSetup modules;
    public bool createASMDEF;
    public bool showPlayingTweens;
    public bool showPausedTweens;

    [Rva(0x4522320)] public DOTweenSettings() { throw new NoImpl(0x4522320); }

    public enum SettingsLocation
    {
        AssetsDirectory = 0,
        DOTweenDirectory = 1,
        DemigiantDirectory = 2,
    }

    public partial class SafeModeOptions
    {
        public DG.Tweening.Core.Enums.SafeModeLogBehaviour logBehaviour;
        public DG.Tweening.Core.Enums.NestedTweenFailureBehaviour nestedTweenFailureBehaviour;

        [Rva(0x14ac250)] public SafeModeOptions() { throw new NoImpl(0x14ac250); }
    }

    public partial class ModulesSetup
    {
        public bool showPanel;
        public bool audioEnabled;
        public bool physicsEnabled;
        public bool physics2DEnabled;
        public bool spriteEnabled;
        public bool uiEnabled;
        public bool textMeshProEnabled;
        public bool tk2DEnabled;
        public bool deAudioEnabled;
        public bool deUnityExtendedEnabled;
        public bool epoOutlineEnabled;

        [Rva(0x4525ba0)] public ModulesSetup() { throw new NoImpl(0x4525ba0); }
    }
}
