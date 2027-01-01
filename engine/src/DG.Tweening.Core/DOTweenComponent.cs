using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public partial class DOTweenComponent : MonoBehaviour, IDOTweenInit
{
    public int inspectorUpdater;
    public float _unscaledTime;
    public float _unscaledDeltaTime;
    public bool _paused;
    public float _pausedTime;
    public bool _isQuitting;
    public bool _duplicateToDestroy;

    [Rva(0x450fd20)] public void Awake() { throw new NoImpl(0x450fd20); }
    [Rva(0x4510da0)] public void Start() { throw new NoImpl(0x4510da0); }
    [Rva(0x4510e70)] public void Update() { _unscaledDeltaTime=Time.realtimeSinceStartup-_unscaledTime;
        if(DOTween.useSmoothDeltaTime && _unscaledDeltaTime>DOTween.maxSmoothUnscaledTime)_unscaledDeltaTime=DOTween.maxSmoothUnscaledTime;
        if(TweenManager.hasActiveDefaultTweens){float delta=DOTween.useSmoothDeltaTime?Time.smoothDeltaTime:Time.deltaTime;TweenManager.Update(UpdateType.Normal,DOTween.timeScale*delta,DOTween.unscaledTimeScale*_unscaledDeltaTime*DOTween.timeScale);}
        _unscaledTime=Time.realtimeSinceStartup;
        if(TweenManager.isUnityEditor){inspectorUpdater++;if(DOTween.showUnityEditorReport&&TweenManager.hasActiveTweens){
            if(TweenManager.totActiveTweeners>DOTween.maxActiveTweenersReached)DOTween.maxActiveTweenersReached=TweenManager.totActiveTweeners;
            if(TweenManager.totActiveSequences>DOTween.maxActiveSequencesReached)DOTween.maxActiveSequencesReached=TweenManager.totActiveSequences;}} }
    [Rva(0x4510360)] public void LateUpdate() { if(TweenManager.hasActiveLateTweens){float delta=DOTween.useSmoothDeltaTime?Time.smoothDeltaTime:Time.deltaTime;TweenManager.Update(UpdateType.Late,DOTween.timeScale*delta,DOTween.unscaledTimeScale*_unscaledDeltaTime*DOTween.timeScale);} }
    [Rva(0x45101c0)] public void FixedUpdate() { if(!TweenManager.hasActiveFixedTweens || !(Time.timeScale>0f))return;
        float scaled=DOTween.timeScale*(DOTween.useSmoothDeltaTime?Time.smoothDeltaTime:Time.deltaTime);
        float raw=DOTween.useSmoothDeltaTime?Time.smoothDeltaTime:Time.deltaTime;
        float independent=(raw/Time.timeScale)*DOTween.unscaledTimeScale*DOTween.timeScale;
        TweenManager.Update(UpdateType.Fixed,scaled,independent); }
    [Rva(0x4510bc0)] public void OnDrawGizmos() { throw new NoImpl(0x4510bc0); }
    [Rva(0x4510560)] public void OnDestroy() { throw new NoImpl(0x4510560); }
    [Rva(0x45104b0)] public void OnApplicationPause(bool pauseStatus) { throw new NoImpl(0x45104b0); }
    [Rva(0x4510510)] public void OnApplicationQuit() { throw new NoImpl(0x4510510); }
    [Rva(0x4510d30)] public IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity) { throw new NoImpl(0x4510d30); }
    [Rva(0x4511220)] public IEnumerator WaitForCompletion(Tween t) { throw new NoImpl(0x4511220); }
    [Rva(0x4511440)] public IEnumerator WaitForRewind(Tween t) { throw new NoImpl(0x4511440); }
    [Rva(0x4511330)] public IEnumerator WaitForKill(Tween t) { throw new NoImpl(0x4511330); }
    [Rva(0x45112a0)] public IEnumerator WaitForElapsedLoops(Tween t, int elapsedLoops) { throw new NoImpl(0x45112a0); }
    [Rva(0x45113b0)] public IEnumerator WaitForPosition(Tween t, float position) { throw new NoImpl(0x45113b0); }
    [Rva(0x45114b0)] public IEnumerator WaitForStart(Tween t) { throw new NoImpl(0x45114b0); }
    [Rva(0x450ff30)] public static void Create() { throw new NoImpl(0x450ff30); }
    [Rva(0x4510090)] public static void DestroyInstance() { throw new NoImpl(0x4510090); }
    [Rva(0x52c1c0)] public DOTweenComponent() { }
}
