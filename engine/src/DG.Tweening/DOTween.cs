using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public partial class DOTween
{
    public static string Version;
    public static bool useSafeMode;
    public static DG.Tweening.Core.Enums.SafeModeLogBehaviour safeModeLogBehaviour;
    public static DG.Tweening.Core.Enums.NestedTweenFailureBehaviour nestedTweenFailureBehaviour;
    public static bool showUnityEditorReport;
    public static float timeScale;
    public static float unscaledTimeScale;
    public static bool useSmoothDeltaTime;
    public static float maxSmoothUnscaledTime;
    public static DG.Tweening.Core.Enums.RewindCallbackMode rewindCallbackMode;
    public static LogBehaviour _logBehaviour;
    public static Func<LogType, object, bool> onWillLog;
    public static bool drawGizmos;
    public static bool debugMode;
    public static bool _fooDebugStoreTargetId;
    public static UpdateType defaultUpdateType;
    public static bool defaultTimeScaleIndependent;
    public static AutoPlay defaultAutoPlay;
    public static bool defaultAutoKill;
    public static LoopType defaultLoopType;
    public static bool defaultRecyclable;
    public static Ease defaultEaseType;
    public static float defaultEaseOvershootOrAmplitude;
    public static float defaultEasePeriod;
    public static DG.Tweening.Core.DOTweenComponent instance;
    public static bool _foo_isQuitting;
    public static int maxActiveTweenersReached;
    public static int maxActiveSequencesReached;
    public static DG.Tweening.Core.SafeModeReport safeModeReport;
    public static List<TweenCallback> GizmosDelegates;
    public static bool initialized;
    public static int _isQuittingFrame;

    public static LogBehaviour logBehaviour
    {
        [Rva(0x44ed9c0)] get { throw new NoImpl(0x44ed9c0); }
        [Rva(0x44edb00)] set { throw new NoImpl(0x44edb00); }
    }
    public static bool debugStoreTargetId
    {
        [Rva(0x44ed850)] get { return debugMode && useSafeMode && _fooDebugStoreTargetId; }
        [Rva(0x44eda10)] set { _fooDebugStoreTargetId = value; }
    }
    public static bool isQuitting
    {
        [Rva(0x44ed8f0)] get
        {
            if (!_foo_isQuitting) return false;
            if (Time.frameCount < 0 || _isQuittingFrame == Time.frameCount) return true;
            _foo_isQuitting = false;
            return false;
        }
        [Rva(0x44eda70)] set { throw new NoImpl(0x44eda70); }
    }
    [Rva(0x44ea140)] public static IDOTweenInit Init(bool? recycleAllByDefault, bool? useSafeMode, LogBehaviour? logBehaviour) { throw new NoImpl(0x44ea140); }
    [Rva(0x44e8ec0)] public static void AutoInit()
    {
        if (!Application.isPlaying || isQuitting) return;
        Init(Resources.Load(Core.DOTweenSettings.AssetName) as Core.DOTweenSettings, null, null, null);
    }
    [Rva(0x44e9a20)] public static IDOTweenInit Init(DG.Tweening.Core.DOTweenSettings settings, bool? recycleAllByDefault, bool? useSafeMode, LogBehaviour? logBehaviour) { throw new NoImpl(0x44e9a20); }
    [Rva(0x44eb810)] public static void SetTweensCapacity(int tweenersCapacity, int sequencesCapacity) { throw new NoImpl(0x44eb810); }
    [Rva(0x44e9320)] public static void Clear(bool destroy) { throw new NoImpl(0x44e9320); }
    [Rva(0x44e9020)] public static void Clear(bool destroy, bool isApplicationQuitting) { throw new NoImpl(0x44e9020); }
    [Rva(0x44e8fe0)] public static void ClearCachedTweens() { throw new NoImpl(0x44e8fe0); }
    [Rva(0x44ed5a0)] public static int Validate() { throw new NoImpl(0x44ed5a0); }
    [Rva(0x44ea7a0)] public static void ManualUpdate(float deltaTime, float unscaledDeltaTime) { throw new NoImpl(0x44ea7a0); }
    [Rva(0x44ec860)] public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> To(DG.Tweening.Core.DOGetter<float> getter, DG.Tweening.Core.DOSetter<float> setter, float endValue, float duration) { return ApplyTo<float,float,Plugins.Options.FloatOptions>(getter,setter,endValue,duration,null); }
    [Rva(0x44ed060)] public static DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<double> getter, DG.Tweening.Core.DOSetter<double> setter, double endValue, float duration) { throw new NoImpl(0x44ed060); }
    [Rva(0x44ecf10)] public static DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<int> getter, DG.Tweening.Core.DOSetter<int> setter, int endValue, float duration) { throw new NoImpl(0x44ecf10); }
    [Rva(0x44ec9b0)] public static DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> To(DG.Tweening.Core.DOGetter<uint> getter, DG.Tweening.Core.DOSetter<uint> setter, uint endValue, float duration) { throw new NoImpl(0x44ec9b0); }
    [Rva(0x44ec660)] public static DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<long> getter, DG.Tweening.Core.DOSetter<long> setter, long endValue, float duration) { throw new NoImpl(0x44ec660); }
    [Rva(0x44ecce0)] public static DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<ulong> getter, DG.Tweening.Core.DOSetter<ulong> setter, ulong endValue, float duration) { throw new NoImpl(0x44ecce0); }
    [Rva(0x44eca50)] public static DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> To(DG.Tweening.Core.DOGetter<string> getter, DG.Tweening.Core.DOSetter<string> setter, string endValue, float duration) { throw new NoImpl(0x44eca50); }
    [Rva(0x44ecc40)] public static DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<Vector2> getter, DG.Tweening.Core.DOSetter<Vector2> setter, Vector2 endValue, float duration) { return ApplyTo<Vector2,Vector2,Plugins.Options.VectorOptions>(getter,setter,endValue,duration,null); }
    [Rva(0x44ec700)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, Vector3 endValue, float duration) { throw new NoImpl(0x44ec700); }
    [Rva(0x44ed100)] public static DG.Tweening.Core.TweenerCore<Vector4, Vector4, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<Vector4> getter, DG.Tweening.Core.DOSetter<Vector4> setter, Vector4 endValue, float duration) { throw new NoImpl(0x44ed100); }
    [Rva(0x44ec7b0)] public static DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> To(DG.Tweening.Core.DOGetter<Quaternion> getter, DG.Tweening.Core.DOSetter<Quaternion> setter, Vector3 endValue, float duration) { return ApplyTo<Quaternion, Vector3, Plugins.Options.QuaternionOptions>(getter, setter, endValue, duration, null); }
    [Rva(0x44ec900)] public static DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> To(DG.Tweening.Core.DOGetter<Color> getter, DG.Tweening.Core.DOSetter<Color> setter, Color endValue, float duration) { throw new NoImpl(0x44ec900); }
    [Rva(0x44ecb90)] public static DG.Tweening.Core.TweenerCore<Rect, Rect, DG.Tweening.Plugins.Options.RectOptions> To(DG.Tweening.Core.DOGetter<Rect> getter, DG.Tweening.Core.DOSetter<Rect> setter, Rect endValue, float duration) { throw new NoImpl(0x44ecb90); }
    [Rva(0x44ecaf0)] public static Tweener To(DG.Tweening.Core.DOGetter<RectOffset> getter, DG.Tweening.Core.DOSetter<RectOffset> setter, RectOffset endValue, float duration) { throw new NoImpl(0x44ecaf0); }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> To<T1, T2, TPlugOptions>(DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin, DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    [Rva(0x44ec590)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> ToAxis(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, float endValue, float duration, AxisConstraint axisConstraint) { throw new NoImpl(0x44ec590); }
    [Rva(0x44ec290)] public static DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> ToAlpha(DG.Tweening.Core.DOGetter<Color> getter, DG.Tweening.Core.DOSetter<Color> setter, float endValue, float duration) { throw new NoImpl(0x44ec290); }
    [Rva(0x44ecd80)] public static Tweener To(DG.Tweening.Core.DOSetter<float> setter, float startValue, float endValue, float duration) { throw new NoImpl(0x44ecd80); }
    [Rva(0x44eaf60)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Punch(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, Vector3 direction, float duration, int vibrato, float elasticity) { throw new NoImpl(0x44eaf60); }
    [Rva(0x44ec0b0)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, float duration, float strength, int vibrato, float randomness, bool ignoreZAxis, bool fadeOut, ShakeRandomnessMode randomnessMode) { throw new NoImpl(0x44ec0b0); }
    [Rva(0x44ebfd0)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, float duration, Vector3 strength, int vibrato, float randomness, bool fadeOut, ShakeRandomnessMode randomnessMode) { throw new NoImpl(0x44ebfd0); }
    [Rva(0x44eb870)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, float duration, Vector3 strength, int vibrato, float randomness, bool ignoreZAxis, bool vectorBased, bool fadeOut, ShakeRandomnessMode randomnessMode) { throw new NoImpl(0x44eb870); }
    [Rva(0x44ec360)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> ToArray(DG.Tweening.Core.DOGetter<Vector3> getter, DG.Tweening.Core.DOSetter<Vector3> setter, Vector3[] endValues, float[] durations) { throw new NoImpl(0x44ec360); }
    [Rva(0x44ecfb0)] public static DG.Tweening.Core.TweenerCore<Color2, Color2, DG.Tweening.Plugins.Options.ColorOptions> To(DG.Tweening.Core.DOGetter<Color2> getter, DG.Tweening.Core.DOSetter<Color2> setter, Color2 endValue, float duration) { throw new NoImpl(0x44ecfb0); }
    [Rva(0x44eb610)] public static Sequence Sequence() { InitCheck(); var s = Core.TweenManager.GetSequence(); s.autoKill=defaultAutoKill; s.isRecyclable=defaultRecyclable; s.isPlaying=defaultAutoPlay == AutoPlay.All || defaultAutoPlay == AutoPlay.AutoPlaySequences; s.loopType=defaultLoopType; s.easeType=Ease.Linear; s.easeOvershootOrAmplitude=defaultEaseOvershootOrAmplitude; s.easePeriod=defaultEasePeriod; return s; }
    [Rva(0x44eb7a0)] public static Sequence Sequence(object target) { throw new NoImpl(0x44eb7a0); }
    [Rva(0x44e9370)] public static int CompleteAll(bool withCallbacks) { throw new NoImpl(0x44e9370); }
    [Rva(0x44e95d0)] public static int Complete(object targetOrId, bool withCallbacks) { throw new NoImpl(0x44e95d0); }
    [Rva(0x44e94d0)] public static int CompleteAndReturnKilledTot() { throw new NoImpl(0x44e94d0); }
    [Rva(0x44e9450)] public static int CompleteAndReturnKilledTot(object targetOrId) { throw new NoImpl(0x44e9450); }
    [Rva(0x44e9540)] public static int CompleteAndReturnKilledTot(object target, object id) { throw new NoImpl(0x44e9540); }
    [Rva(0x44e93e0)] public static int CompleteAndReturnKilledTotExceptFor(object[] excludeTargetsOrIds) { throw new NoImpl(0x44e93e0); }
    [Rva(0x44e9660)] public static int FlipAll() { throw new NoImpl(0x44e9660); }
    [Rva(0x44e96d0)] public static int Flip(object targetOrId) { throw new NoImpl(0x44e96d0); }
    [Rva(0x44e9750)] public static int GotoAll(float to, bool andPlay) { throw new NoImpl(0x44e9750); }
    [Rva(0x44e97d0)] public static int Goto(object targetOrId, float to, bool andPlay) { throw new NoImpl(0x44e97d0); }
    [Rva(0x44ea4a0)] public static int KillAll(bool complete) { throw new NoImpl(0x44ea4a0); }
    [Rva(0x44ea330)] public static int KillAll(bool complete, object[] idsOrTargetsToExclude) { throw new NoImpl(0x44ea330); }
    [Rva(0x44ea670)] public static int Kill(object targetOrId, bool complete) { if(targetOrId == null)return 0; int completed=complete ? Core.TweenManager.FilteredOperation(Core.Enums.OperationType.Complete,Core.Enums.FilterType.TargetOrId,targetOrId,true,0f,null,null) : 0; return completed + Core.TweenManager.FilteredOperation(Core.Enums.OperationType.Despawn,Core.Enums.FilterType.TargetOrId,targetOrId,false,0f,null,null); }
    [Rva(0x44ea520)] public static int Kill(object target, object id, bool complete) { throw new NoImpl(0x44ea520); }
    [Rva(0x44ea8c0)] public static int PauseAll() { throw new NoImpl(0x44ea8c0); }
    [Rva(0x44ea930)] public static int Pause(object targetOrId) { throw new NoImpl(0x44ea930); }
    [Rva(0x44eaa30)] public static int PlayAll() { throw new NoImpl(0x44eaa30); }
    [Rva(0x44eadc0)] public static int Play(object targetOrId) { throw new NoImpl(0x44eadc0); }
    [Rva(0x44eae40)] public static int Play(object target, object id) { throw new NoImpl(0x44eae40); }
    [Rva(0x44eaaa0)] public static int PlayBackwardsAll() { throw new NoImpl(0x44eaaa0); }
    [Rva(0x44eab10)] public static int PlayBackwards(object targetOrId) { throw new NoImpl(0x44eab10); }
    [Rva(0x44eab90)] public static int PlayBackwards(object target, object id) { throw new NoImpl(0x44eab90); }
    [Rva(0x44eac30)] public static int PlayForwardAll() { throw new NoImpl(0x44eac30); }
    [Rva(0x44eaca0)] public static int PlayForward(object targetOrId) { throw new NoImpl(0x44eaca0); }
    [Rva(0x44ead20)] public static int PlayForward(object target, object id) { throw new NoImpl(0x44ead20); }
    [Rva(0x44eb350)] public static int RestartAll(bool includeDelay) { throw new NoImpl(0x44eb350); }
    [Rva(0x44eb470)] public static int Restart(object targetOrId, bool includeDelay, float changeDelayTo) { throw new NoImpl(0x44eb470); }
    [Rva(0x44eb3c0)] public static int Restart(object target, object id, bool includeDelay, float changeDelayTo) { throw new NoImpl(0x44eb3c0); }
    [Rva(0x44eb510)] public static int RewindAll(bool includeDelay) { throw new NoImpl(0x44eb510); }
    [Rva(0x44eb580)] public static int Rewind(object targetOrId, bool includeDelay) { throw new NoImpl(0x44eb580); }
    [Rva(0x44ec1a0)] public static int SmoothRewindAll() { throw new NoImpl(0x44ec1a0); }
    [Rva(0x44ec210)] public static int SmoothRewind(object targetOrId) { throw new NoImpl(0x44ec210); }
    [Rva(0x44ed1b0)] public static int TogglePauseAll() { throw new NoImpl(0x44ed1b0); }
    [Rva(0x44ed220)] public static int TogglePause(object targetOrId) { throw new NoImpl(0x44ed220); }
    [Rva(0x44ea2a0)] public static bool IsTweening(object targetOrId, bool alsoCheckIfIsPlaying) { throw new NoImpl(0x44ea2a0); }
    [Rva(0x44ed340)] public static int TotalActiveTweens() { throw new NoImpl(0x44ed340); }
    [Rva(0x44ed2f0)] public static int TotalActiveTweeners() { throw new NoImpl(0x44ed2f0); }
    [Rva(0x44ed2a0)] public static int TotalActiveSequences() { throw new NoImpl(0x44ed2a0); }
    [Rva(0x44ed390)] public static int TotalPlayingTweens() { throw new NoImpl(0x44ed390); }
    [Rva(0x44ed3d0)] public static int TotalTweensById(object id, bool playingOnly) { throw new NoImpl(0x44ed3d0); }
    [Rva(0x44eaee0)] public static List<Tween> PlayingTweens(List<Tween> fillableList) { throw new NoImpl(0x44eaee0); }
    [Rva(0x44ea9b0)] public static List<Tween> PausedTweens(List<Tween> fillableList) { throw new NoImpl(0x44ea9b0); }
    [Rva(0x44ed440)] public static List<Tween> TweensById(object id, bool playingOnly, List<Tween> fillableList) { throw new NoImpl(0x44ed440); }
    [Rva(0x44ed500)] public static List<Tween> TweensByTarget(object target, bool playingOnly, List<Tween> fillableList) { throw new NoImpl(0x44ed500); }
    [Rva(0x44e9870)] public static void InitCheck() { if (!initialized && Application.isPlaying && !isQuitting) AutoInit(); }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ApplyTo<T1, T2, TPlugOptions>(DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        InitCheck();
        var t = Core.TweenManager.GetTweener<T1, T2, TPlugOptions>();
        if (Tweener.Setup(t, getter, setter, endValue, duration, plugin)) return t;
        Core.TweenManager.Despawn(t, true);
        return null;
    }
    [Rva(0x52acc0)] public DOTween() { }
    static DOTween() { } // .cctor 0x44ed5e0: static data is imported from original memory
}
