using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public static partial class TweenManager
{
    public const int _DefaultMaxTweeners = 200;
    public const int _DefaultMaxSequences = 50;
    public const string _MaxTweensReached = "Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup";
    public const float _EpsilonVsTimeCheck = 9.99999997e-07f;
    public static bool isUnityEditor;
    public static bool isDebugBuild;
    public static int maxActive;
    public static int maxTweeners;
    public static int maxSequences;
    public static bool hasActiveTweens;
    public static bool hasActiveDefaultTweens;
    public static bool hasActiveLateTweens;
    public static bool hasActiveFixedTweens;
    public static bool hasActiveManualTweens;
    public static int totActiveTweens;
    public static int totActiveDefaultTweens;
    public static int totActiveLateTweens;
    public static int totActiveFixedTweens;
    public static int totActiveManualTweens;
    public static int totActiveTweeners;
    public static int totActiveSequences;
    public static int totPooledTweeners;
    public static int totPooledSequences;
    public static int totTweeners;
    public static int totSequences;
    public static bool isUpdateLoop;
    public static Tween[] _activeTweens;
    public static Tween[] _pooledTweeners;
    public static Stack<Tween> _PooledSequences;
    public static List<Tween> _KillList;
    public static Dictionary<Tween, TweenLink> _TweenLinks;
    public static int _totTweenLinks;
    public static int _maxActiveLookupId;
    public static bool _requiresActiveReorganization;
    public static int _reorganizeFromId;
    public static int _minPooledTweenerId;
    public static int _maxPooledTweenerId;
    public static bool _despawnAllCalledFromUpdateLoopCallback;

    static TweenManager() { } // .cctor 0x452bce0: static data is imported from original memory
    public static TweenerCore<T1, T2, TPlugOptions> GetTweener<T1, T2, TPlugOptions>() where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        if (totPooledTweeners > 0)
        {
            for (int index = _maxPooledTweenerId; index >= _minPooledTweenerId; --index)
            {
                var item = _pooledTweeners[index];
                if (item == null || item.typeofT1 != typeof(T1) || item.typeofT2 != typeof(T2)
                    || item.typeofTPlugOptions != typeof(TPlugOptions)) continue;
                var match = (TweenerCore<T1, T2, TPlugOptions>)item;
                AddActiveTween(match);
                _pooledTweeners[index] = null;
                if (_maxPooledTweenerId != _minPooledTweenerId)
                {
                    if (index == _maxPooledTweenerId) --_maxPooledTweenerId;
                    else if (index == _minPooledTweenerId) ++_minPooledTweenerId;
                }
                --totPooledTweeners;
                return match;
            }
            if (totTweeners >= maxTweeners)
            {
                _pooledTweeners[_maxPooledTweenerId] = null;
                --_maxPooledTweenerId;
                --totPooledTweeners;
                --totTweeners;
            }
        }
        else if (totTweeners >= maxTweeners - 1)
        {
            int oldTweeners = maxTweeners;
            int oldSequences = maxSequences;
            IncreaseCapacities(CapacityIncreaseMode.TweenersOnly);
            if (Debugger.logPriority >= 1)
                Debugger.LogWarning(_MaxTweensReached.Replace("#0", oldTweeners + "/" + oldSequences)
                    .Replace("#1", maxTweeners + "/" + maxSequences), null);
        }
        var result = new TweenerCore<T1, T2, TPlugOptions>();
        ++totTweeners;
        AddActiveTween(result);
        return result;
    }
    [Rva(0x4528550)] public static Sequence GetSequence()
    {
        if (totPooledSequences > 0)
        {
            var pooled = (Sequence)_PooledSequences.Pop();
            AddActiveTween(pooled);
            --totPooledSequences;
            return pooled;
        }
        if (totSequences >= maxSequences - 1)
        {
            int oldTweeners = maxTweeners;
            int oldSequences = maxSequences;
            IncreaseCapacities(CapacityIncreaseMode.SequencesOnly);
            if (Debugger.logPriority >= 1)
                Debugger.LogWarning(_MaxTweensReached.Replace("#0", oldTweeners + "/" + oldSequences)
                    .Replace("#1", maxTweeners + "/" + maxSequences), null);
        }
        var s = new Sequence();
        ++totSequences;
        AddActiveTween(s);
        return s;
    }
    [Rva(0x452ac00)] public static void SetUpdateType(Tween t, UpdateType updateType, bool isIndependentUpdate) { if(!t.active || t.updateType==updateType){t.isIndependentUpdate=isIndependentUpdate;t.updateType=updateType;return;}switch(t.updateType){case UpdateType.Normal:totActiveDefaultTweens--;hasActiveDefaultTweens=totActiveDefaultTweens>0;break;case UpdateType.Late:totActiveLateTweens--;hasActiveLateTweens=totActiveLateTweens>0;break;case UpdateType.Fixed:totActiveFixedTweens--;hasActiveFixedTweens=totActiveFixedTweens>0;break;default:totActiveManualTweens--;hasActiveManualTweens=totActiveManualTweens>0;break;}t.updateType=updateType;t.isIndependentUpdate=isIndependentUpdate;switch(updateType){case UpdateType.Normal:totActiveDefaultTweens++;hasActiveDefaultTweens=true;break;case UpdateType.Late:totActiveLateTweens++;hasActiveLateTweens=true;break;case UpdateType.Fixed:totActiveFixedTweens++;hasActiveFixedTweens=true;break;default:totActiveManualTweens++;hasActiveManualTweens=true;break;} }
    [Rva(0x4525ca0)] public static void AddActiveTweenToSequence(Tween t) { RemoveActiveTween(t); }
    [Rva(0x4526570)] public static int DespawnAll() { throw new NoImpl(0x4526570); }
    [Rva(0x45268a0)] public static void Despawn(Tween t, bool modifyActiveLists)
    {
        if (t.onKill != null) Tween.OnTweenCallback(t.onKill, t);
        if (modifyActiveLists) RemoveActiveTween(t);
        if (t.tweenType == TweenType.Tweener)
        {
            if (t.isRecyclable)
            {
                if (_maxPooledTweenerId == -1)
                {
                    _maxPooledTweenerId = maxTweeners - 1;
                    _minPooledTweenerId = maxTweeners - 1;
                }
                if (_maxPooledTweenerId < maxTweeners - 1)
                {
                    _pooledTweeners[_maxPooledTweenerId + 1] = t;
                    ++_maxPooledTweenerId;
                    if (_minPooledTweenerId > _maxPooledTweenerId) _minPooledTweenerId = _maxPooledTweenerId;
                }
                else
                {
                    for (int i = _maxPooledTweenerId; i >= 0; --i)
                    {
                        if (_pooledTweeners[i] != null) continue;
                        _pooledTweeners[i] = t;
                        if (i < _minPooledTweenerId) _minPooledTweenerId = i;
                        if (_maxPooledTweenerId < _minPooledTweenerId) _maxPooledTweenerId = _minPooledTweenerId;
                        break;
                    }
                }
                ++totPooledTweeners;
            }
            else --totTweeners;
        }
        else if (t.tweenType == TweenType.Sequence)
        {
            if (t.isRecyclable)
            {
                _PooledSequences.Push(t);
                ++totPooledSequences;
            }
            else --totSequences;
            var sequence = (Sequence)t;
            int count = sequence.sequencedTweens.Count;
            for (int i = 0; i < count; ++i) Despawn(sequence.sequencedTweens[i], false);
        }
        t.active = false;
        t.Reset();
    }
    [Rva(0x45295e0)] public static void PurgeAll(bool isApplicationQuitting) { throw new NoImpl(0x45295e0); }
    [Rva(0x4529b10)] public static void PurgePools() { throw new NoImpl(0x4529b10); }
    [Rva(0x45260b0)] public static void AddTweenLink(Tween t, TweenLink tweenLink) { throw new NoImpl(0x45260b0); }
    [Rva(0x452a2f0)] public static void RemoveTweenLink(Tween t) { throw new NoImpl(0x452a2f0); }
    [Rva(0x452a700)] public static void ResetCapacities() { throw new NoImpl(0x452a700); }
    [Rva(0x452aae0)] public static void SetCapacities(int tweenersCapacity, int sequencesCapacity) { throw new NoImpl(0x452aae0); }
    [Rva(0x452ba00)] public static int Validate() { throw new NoImpl(0x452ba00); }
    [Rva(0x452b3f0)] public static void Update(UpdateType updateType, float deltaTime, float independentTime)
    {
        if (_requiresActiveReorganization) ReorganizeActiveTweens();
        isUpdateLoop = true;
        bool needsCleanup = false;
        int end = _maxActiveLookupId + 1;
        for (int i = 0; i < end; ++i)
        {
            Tween t = _activeTweens[i];
            if (t == null || t.updateType != updateType) continue;
            if (Update(t, deltaTime, independentTime, false)) needsCleanup = true;
        }
        if (needsCleanup)
        {
            if (_despawnAllCalledFromUpdateLoopCallback)
            {
                _despawnAllCalledFromUpdateLoopCallback = false;
            }
            else
            {
                var tweens = _KillList;
                for (int i = tweens.Count - 1; i >= 0; --i) Despawn(tweens[i], true);
            }
            _KillList.Clear();
        }
        isUpdateLoop = false;
    }
    [Rva(0x452b750)] public static bool Update(Tween t, float deltaTime, float independentTime, bool isSingleTweenManualUpdate)
    {
        if (_totTweenLinks > 0) EvaluateTweenLink(t);
        if (!t.active)
        {
            MarkForKilling(t, isSingleTweenManualUpdate);
            return true;
        }
        if (!t.isPlaying) return false;
        t.creationLocked = true;
        float dt = (t.isIndependentUpdate ? independentTime : deltaTime) * t.timeScale;
        if (dt < _EpsilonVsTimeCheck && dt > -_EpsilonVsTimeCheck) return false;
        if (!t.delayComplete)
        {
            dt = t.UpdateDelay(dt + t.elapsedDelay);
            if (dt <= -1f)
            {
                MarkForKilling(t, isSingleTweenManualUpdate);
                return true;
            }
            if (dt <= 0f) return false;
            if (t.playedOnce && t.onPlay != null) Tween.OnTweenCallback(t.onPlay, t);
        }
        if (!t.startupDone && !t.Startup())
        {
            MarkForKilling(t, isSingleTweenManualUpdate);
            return true;
        }
        float position = t.position;
        bool wasAtEnd = position >= t.duration;
        int completedLoops = t.completedLoops;
        if (t.duration <= 0f)
        {
            position = 0f;
            completedLoops = t.loops == -1 ? completedLoops + 1 : t.loops;
        }
        else
        {
            if (t.isBackwards)
            {
                position -= dt;
                while (position < 0f && completedLoops >= 0)
                {
                    position += t.duration;
                    --completedLoops;
                }
                if (completedLoops < 0 || (wasAtEnd && completedLoops < 1))
                {
                    position = 0f;
                    completedLoops = wasAtEnd ? 1 : 0;
                }
            }
            else
            {
                position += dt;
                while (position >= t.duration && (t.loops == -1 || completedLoops < t.loops))
                {
                    position -= t.duration;
                    ++completedLoops;
                }
            }
            if (wasAtEnd) --completedLoops;
            if (t.loops != -1 && completedLoops >= t.loops) position = t.duration;
        }
        if (!Tween.DoGoto(t, position, completedLoops, DG.Tweening.Core.Enums.UpdateMode.Update)) return false;
        MarkForKilling(t, isSingleTweenManualUpdate);
        return true;
    }
    [Rva(0x4527550)] public static int FilteredOperation(DG.Tweening.Core.Enums.OperationType operationType, DG.Tweening.Core.Enums.FilterType filterType, object id, bool optionalBool, float optionalFloat, object optionalObj, object[] optionalArray)
    {
        int excludedCount = optionalArray == null ? 0 : optionalArray.Length;
        bool remove = false;
        bool byString = false;
        bool byInt = false;
        string stringKey = null;
        int intKey = 0;
        if (filterType == Enums.FilterType.TargetOrId || filterType == Enums.FilterType.TargetAndId)
        {
            if (id is string text) { byString = true; stringKey = text; }
            else if (id is int number) { byInt = true; intKey = number; }
        }
        int count = 0;
        for (int index = _maxActiveLookupId; index >= 0; --index)
        {
            Tween t = _activeTweens[index];
            if (t == null || !t.active) continue;
            bool matches;
            switch (filterType)
            {
                case Enums.FilterType.All:
                    matches = true;
                    break;
                case Enums.FilterType.TargetOrId:
                    if (byString) matches = t.stringId != null && t.stringId == stringKey;
                    else if (byInt) matches = t.intId == intKey;
                    else matches = (t.id != null && id.Equals(t.id)) || (t.target != null && id.Equals(t.target));
                    break;
                case Enums.FilterType.TargetAndId:
                    if (byString) matches = t.target != null && t.stringId == stringKey;
                    else if (byInt) matches = t.target != null && t.intId == intKey;
                    else matches = t.id != null && t.target != null && optionalObj != null && id.Equals(t.id);
                    matches = matches && optionalObj != null && optionalObj.Equals(t.target);
                    break;
                case Enums.FilterType.AllExceptTargetsOrIds:
                    matches = true;
                    for (int j = 0; j < excludedCount; ++j)
                    {
                        object exclude = optionalArray[j];
                        // 0x4527778–0x452781c retains both typed keys across iterations.
                        if (exclude is string str) { byString = true; stringKey = str; }
                        else if (exclude is int num) { byInt = true; intKey = num; }
                        if ((byString && t.stringId == stringKey) || (byInt && t.intId == intKey)
                            || (t.id != null && exclude.Equals(t.id)) || (t.target != null && exclude.Equals(t.target)))
                        {
                            matches = false;
                            break;
                        }
                    }
                    break;
                default:
                    continue;
            }
            if (!matches) continue;
            switch (operationType)
            {
                case Enums.OperationType.Complete:
                    bool autoKill = t.autoKill;
                    if (!t.startupDone) ForceInit(t, false);
                    if (!Complete(t, false, optionalFloat > 0f ? Enums.UpdateMode.Update : Enums.UpdateMode.Goto)) break;
                    if (!optionalBool || autoKill) ++count;
                    if (!autoKill) break;
                    if (isUpdateLoop) t.active = false;
                    else { remove = true; _KillList.Add(t); }
                    break;
                case Enums.OperationType.Despawn:
                    t.active = false;
                    ++count;
                    if (!isUpdateLoop)
                    {
                        Despawn(t, false);
                        remove = true;
                        _KillList.Add(t);
                    }
                    break;
                case Enums.OperationType.Flip:
                    t.isBackwards = !t.isBackwards;
                    ++count;
                    break;
                case Enums.OperationType.Goto:
                    if (!t.startupDone) ForceInit(t, false);
                    Goto(t, optionalFloat, optionalBool, Enums.UpdateMode.Goto);
                    ++count;
                    break;
                case Enums.OperationType.Pause: if (Pause(t)) ++count; break;
                case Enums.OperationType.Play: if (Play(t)) ++count; break;
                case Enums.OperationType.PlayForward: if (PlayForward(t)) ++count; break;
                case Enums.OperationType.PlayBackwards: if (PlayBackwards(t)) ++count; break;
                case Enums.OperationType.Rewind: if (Rewind(t, optionalBool)) ++count; break;
                case Enums.OperationType.SmoothRewind: if (SmoothRewind(t)) ++count; break;
                case Enums.OperationType.Restart: if (Restart(t, optionalBool, optionalFloat)) ++count; break;
                case Enums.OperationType.TogglePause: if (TogglePause(t)) ++count; break;
                case Enums.OperationType.IsTweening:
                    if ((!t.isComplete || !t.autoKill) && (!optionalBool || t.isPlaying)) ++count;
                    break;
            }
        }
        if (remove)
        {
            for (int j = _KillList.Count - 1; j >= 0; --j)
            {
                var t = _KillList[j];
                if (t.activeId != -1) RemoveActiveTween(t);
            }
            _KillList.Clear();
        }
        return count;
    }
    [Rva(0x4526390)] public static bool Complete(Tween t, bool modifyActiveLists, DG.Tweening.Core.Enums.UpdateMode updateMode) { if(t.loops == -1 || t.isComplete)return false; Tween.DoGoto(t,t.duration,t.loops,updateMode); t.isPlaying=false; if(t.autoKill && t.active){if(isUpdateLoop)t.active=false;else Despawn(t,modifyActiveLists);} return true; }
    [Rva(0x4528250)] public static bool Flip(Tween t) { t.isBackwards = !t.isBackwards; return true; }
    [Rva(0x4528270)] public static void ForceInit(Tween t, bool isSequenced) { if(t.startupDone || t.Startup() || isSequenced)return; if(!isUpdateLoop)RemoveActiveTween(t);else t.active=false; }
    [Rva(0x4528c00)] public static bool Goto(Tween t, float to, bool andPlay, DG.Tweening.Core.Enums.UpdateMode updateMode) { bool wasPlaying=t.isPlaying;t.isPlaying=andPlay;t.delayComplete=true;t.elapsedDelay=t.delay;
        int loops=t.duration<=0f?1:unchecked((int)Math.Floor((double)(to/t.duration)));float pos=to%t.duration;
        if(t.loops!=-1 && loops>=t.loops){loops=t.loops;pos=t.duration;}else if(pos>=t.duration)pos=0f;
        bool res=Tween.DoGoto(t,pos,loops,updateMode);if(!andPlay&&wasPlaying&&!res&&t.onPause!=null)Tween.OnTweenCallback(t.onPause,t);return res; }
    [Rva(0x4529170)] public static bool Pause(Tween t)
    {
        if (!t.isPlaying) return false;
        t.isPlaying = false;
        if (t.onPause != null) Tween.OnTweenCallback(t.onPause, t);
        return true;
    }
    [Rva(0x4529550)] public static bool Play(Tween t) { if(t.isPlaying || (t.isBackwards ? !(t.completedLoops>0 || t.position>0f) : t.isComplete))return false; t.isPlaying=true; if(t.playedOnce && t.delayComplete && t.onPlay!=null)Tween.OnTweenCallback(t.onPlay,t); return true; }
    [Rva(0x45291c0)] public static bool PlayBackwards(Tween t)
    {
        if (t.completedLoops == 0 && t.position <= 0f)
        {
            if (t.onRewind != null && DOTween.rewindCallbackMode == Enums.RewindCallbackMode.FireAlways)
                t.onRewind();
            t.isBackwards = true;
            t.isPlaying = false;
            return false;
        }
        if (t.isBackwards) return Play(t);
        t.isBackwards = true;
        Play(t);
        return true;
    }
    [Rva(0x45293d0)] public static bool PlayForward(Tween t)
    {
        if (t.isComplete)
        {
            t.isBackwards = false;
            t.isPlaying = false;
            return false;
        }
        if (!t.isBackwards) return Play(t);
        t.isBackwards = false;
        Play(t);
        return true;
    }
    [Rva(0x452a840)] public static bool Restart(Tween t, bool includeDelay, float changeDelayTo)
    {
        bool wasPaused = !t.isPlaying;
        t.isBackwards = false;
        if (changeDelayTo >= 0f && t.tweenType == TweenType.Tweener) t.delay = changeDelayTo;
        Rewind(t, includeDelay);
        t.isPlaying = true;
        if (wasPaused && t.playedOnce && t.delayComplete && t.onPlay != null) Tween.OnTweenCallback(t.onPlay, t);
        return true;
    }
    [Rva(0x452a930)] public static bool Rewind(Tween t, bool includeDelay)
    {
        bool changed = false;
        bool wasPlaying = t.isPlaying;
        t.isPlaying = false;
        if (t.delay > 0f)
        {
            changed = includeDelay ? t.elapsedDelay > 0f : t.elapsedDelay < t.delay;
            t.elapsedDelay = includeDelay ? 0f : t.delay;
            t.delayComplete = !includeDelay;
        }
        if (t.position > 0f || t.completedLoops > 0 || !t.startupDone)
        {
            changed = true;
            if (!Tween.DoGoto(t, 0f, 0, Enums.UpdateMode.Goto) && wasPlaying && t.onPause != null)
                Tween.OnTweenCallback(t.onPause, t);
        }
        else if (t.onRewind != null && DOTween.rewindCallbackMode != Enums.RewindCallbackMode.FireIfPositionChanged)
            t.onRewind();
        return changed;
    }
    [Rva(0x452aee0)] public static bool SmoothRewind(Tween t)
    {
        bool changed = false;
        if (t.delay > 0f)
        {
            changed = t.elapsedDelay < t.delay;
            t.elapsedDelay = t.delay;
            t.delayComplete = true;
        }
        if (t.position > 0f || t.completedLoops > 0 || !t.startupDone)
        {
            if (t.loopType != LoopType.Incremental)
                TweenExtensions.Goto(t, TweenExtensions.ElapsedDirectionalPercentage(t) * t.duration, false);
            TweenExtensions.PlayBackwards(t);
            return true;
        }
        t.isPlaying = false;
        if (t.onRewind != null && DOTween.rewindCallbackMode == Enums.RewindCallbackMode.FireAlways) t.onRewind();
        return changed;
    }
    [Rva(0x452b060)] public static bool TogglePause(Tween t) { return t.isPlaying ? Pause(t) : Play(t); }
    [Rva(0x452b2b0)] public static int TotalPooledTweens() { throw new NoImpl(0x452b2b0); }
    [Rva(0x452b170)] public static int TotalPlayingTweens() { throw new NoImpl(0x452b170); }
    [Rva(0x452b310)] public static int TotalTweensById(object id, bool playingOnly) { throw new NoImpl(0x452b310); }
    [Rva(0x4528350)] public static List<Tween> GetActiveTweens(bool playing, List<Tween> fillableList) { throw new NoImpl(0x4528350); }
    [Rva(0x4528870)] public static List<Tween> GetTweensById(object id, bool playingOnly, List<Tween> fillableList) { throw new NoImpl(0x4528870); }
    [Rva(0x4526f20)] public static int DoGetTweensById(object id, bool playingOnly, bool addToList, List<Tween> fillableList) { throw new NoImpl(0x4526f20); }
    [Rva(0x45289e0)] public static List<Tween> GetTweensByTarget(object target, bool playingOnly, List<Tween> fillableList) { throw new NoImpl(0x45289e0); }
    [Rva(0x4529080)] public static void MarkForKilling(Tween t, bool isSingleTweenManualUpdate) { if(isSingleTweenManualUpdate && !isUpdateLoop){Despawn(t,true);return;} t.active=false; _KillList.Add(t); }
    [Rva(0x4527180)] public static void EvaluateTweenLink(Tween t) { throw new NoImpl(0x4527180); }
    [Rva(0x4525cf0)] public static void AddActiveTween(Tween t)
    {
        if (_requiresActiveReorganization) ReorganizeActiveTweens();
        if (totActiveTweens < 0)
        {
            Debugger.LogAddActiveTweenError("totActiveTweens < 0", t);
            totActiveTweens = 0;
        }
        t.active = true;
        t.updateType = DOTween.defaultUpdateType;
        t.isIndependentUpdate = DOTween.defaultTimeScaleIndependent;
        _maxActiveLookupId = totActiveTweens;
        t.activeId = totActiveTweens;
        _activeTweens[totActiveTweens] = t;
        switch (t.updateType)
        {
            case UpdateType.Normal: ++totActiveDefaultTweens; hasActiveDefaultTweens = true; break;
            case UpdateType.Late: ++totActiveLateTweens; hasActiveLateTweens = true; break;
            case UpdateType.Fixed: ++totActiveFixedTweens; hasActiveFixedTweens = true; break;
            default: ++totActiveManualTweens; hasActiveManualTweens = true; break;
        }
        ++totActiveTweens;
        if (t.tweenType == TweenType.Tweener) ++totActiveTweeners;
        else ++totActiveSequences;
        hasActiveTweens = true;
    }
    [Rva(0x452a3d0)] public static void ReorganizeActiveTweens() { if(totActiveTweens<=0)_maxActiveLookupId=-1;else if(_reorganizeFromId==_maxActiveLookupId)_maxActiveLookupId--;else{
        int end=_maxActiveLookupId+1;_maxActiveLookupId=_reorganizeFromId-1;int holes=1;
        for(int i=_reorganizeFromId+1;i<end;i++){var t=_activeTweens[i];if(t==null){holes++;continue;}
        int id=i-holes;_maxActiveLookupId=id;t.activeId=id;_activeTweens[id]=t;_activeTweens[i]=null;}}
        _requiresActiveReorganization=false;_reorganizeFromId=-1; }
    [Rva(0x45264b0)] public static void DespawnActiveTweens(List<Tween> tweens) { throw new NoImpl(0x45264b0); }
    [Rva(0x4529cb0)] public static void RemoveActiveTween(Tween t)
    {
        int id = t.activeId;
        if (_totTweenLinks > 0 && _TweenLinks.ContainsKey(t))
        {
            _TweenLinks.Remove(t);
            --_totTweenLinks;
        }
        t.activeId = -1;
        _requiresActiveReorganization = true;
        if (_reorganizeFromId == -1 || _reorganizeFromId > id) _reorganizeFromId = id;
        _activeTweens[id] = null;
        switch (t.updateType)
        {
            case UpdateType.Normal:
                if (totActiveDefaultTweens > 0) hasActiveDefaultTweens = --totActiveDefaultTweens > 0;
                else Debugger.LogRemoveActiveTweenError("totActiveDefaultTweens < 0", t);
                break;
            case UpdateType.Late:
                if (totActiveLateTweens > 0) hasActiveLateTweens = --totActiveLateTweens > 0;
                else Debugger.LogRemoveActiveTweenError("totActiveLateTweens < 0", t);
                break;
            case UpdateType.Fixed:
                if (totActiveFixedTweens > 0) hasActiveFixedTweens = --totActiveFixedTweens > 0;
                else Debugger.LogRemoveActiveTweenError("totActiveFixedTweens < 0", t);
                break;
            default:
                if (totActiveManualTweens > 0) hasActiveManualTweens = --totActiveManualTweens > 0;
                else Debugger.LogRemoveActiveTweenError("totActiveManualTweens < 0", t);
                break;
        }
        --totActiveTweens;
        hasActiveTweens = totActiveTweens > 0;
        if (t.tweenType == TweenType.Tweener) --totActiveTweeners;
        else --totActiveSequences;
        if (totActiveTweens < 0)
        {
            totActiveTweens = 0;
            Debugger.LogRemoveActiveTweenError("totActiveTweens < 0", t);
        }
        if (totActiveTweeners < 0)
        {
            totActiveTweeners = 0;
            Debugger.LogRemoveActiveTweenError("totActiveTweeners < 0", t);
        }
        if (totActiveSequences < 0)
        {
            totActiveSequences = 0;
            Debugger.LogRemoveActiveTweenError("totActiveSequences < 0", t);
        }
    }
    [Rva(0x45262f0)] public static void ClearTweenArray(Tween[] tweens) { throw new NoImpl(0x45262f0); }
    [Rva(0x4528d80)] public static void IncreaseCapacities(CapacityIncreaseMode increaseMode) { throw new NoImpl(0x4528d80); }
    [Rva(0x4528fc0)] public static void ManageOnRewindCallbackWhenAlreadyRewinded(Tween t, bool isPlayBackwardsOrSmoothRewind) { throw new NoImpl(0x4528fc0); }

    public enum CapacityIncreaseMode
    {
        TweenersAndSequences = 0,
        TweenersOnly = 1,
        SequencesOnly = 2,
    }
}
