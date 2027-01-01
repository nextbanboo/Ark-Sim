using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public sealed partial class Sequence : Tween
{
    public List<Tween> sequencedTweens;
    public List<DG.Tweening.Core.ABSSequentiable> _sequencedObjs;
    public float lastTweenInsertTime;

    [Rva(0x44f0df0)] public Sequence() { sequencedTweens=new List<Tween>(); _sequencedObjs=new List<Core.ABSSequentiable>(); tweenType=TweenType.Sequence; Reset(); }
    [Rva(0x44f0310)] public static Sequence DoPrepend(Sequence inSequence, Tween t) { throw new NoImpl(0x44f0310); }
    [Rva(0x44f0070)] public static Sequence DoInsert(Sequence inSequence, Tween t, float atPosition)
    {
        Core.TweenManager.AddActiveTweenToSequence(t);
        atPosition += t.delay;
        inSequence.lastTweenInsertTime = atPosition;
        t.creationLocked = true;
        t.isSequenced = true;
        t.sequenceParent = inSequence;
        if (t.loops == -1)
        {
            t.loops = int.MaxValue;
            Core.Debugger.LogWarning("Infinite loops aren't allowed inside a Sequence (only on the Sequence itself) and will be changed to int.MaxValue", t);
        }
        float tweenDuration = t.loops * t.duration;
        t.autoKill = false;
        t.elapsedDelay = t.delay = 0f;
        t.delayComplete = true;
        if (t.isSpeedBased)
        {
            t.isSpeedBased = false;
            Core.Debugger.LogWarning("SpeedBased tweens are not allowed inside a Sequence: interpreting speed as duration", t);
        }
        t.sequencedPosition = atPosition;
        t.sequencedEndPosition = tweenDuration + atPosition;
        if (t.sequencedEndPosition > inSequence.duration) inSequence.duration = t.sequencedEndPosition;
        inSequence._sequencedObjs.Add(t);
        inSequence.sequencedTweens.Add(t);
        return inSequence;
    }
    [Rva(0x44efb20)] public static Sequence DoAppendInterval(Sequence inSequence, float interval) { inSequence.lastTweenInsertTime=inSequence.duration;inSequence.duration=interval+inSequence.duration;return inSequence; }
    [Rva(0x44f0230)] public static Sequence DoPrependInterval(Sequence inSequence, float interval) { inSequence.lastTweenInsertTime=0f;inSequence.duration=interval+inSequence.duration;int n=inSequence._sequencedObjs.Count;for(int i=0;i<n;i++){var item=inSequence._sequencedObjs[i];item.sequencedPosition=interval+item.sequencedPosition;item.sequencedEndPosition=interval+item.sequencedEndPosition;}return inSequence; }
    [Rva(0x44effa0)] public static Sequence DoInsertCallback(Sequence inSequence, TweenCallback callback, float atPosition) { throw new NoImpl(0x44effa0); }
    [Rva(0x44f0cf0)] public override float UpdateDelay(float elapsed) { if(elapsed>delay){elapsedDelay=delay; delayComplete=true; return elapsed-delay;} elapsedDelay=elapsed; return 0f; }
    [Rva(0x44f0860)] public override void Reset() { base.Reset(); sequencedTweens.Clear(); _sequencedObjs.Clear(); lastTweenInsertTime=0f; }
    [Rva(0x44f0d20)] public override bool Validate() { int n=sequencedTweens.Count;for(int i=0;i<n;i++)if(!sequencedTweens[i].Validate())return false;return true; }
    [Rva(0x44f0ce0)] public override bool Startup() { return DoStartup(this); }
    [Rva(0x44efb00)] public override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice) { return DoApplyTween(this,prevPosition,prevCompletedLoops,newCompletedSteps,useInversePosition,updateMode); }
    [Rva(0x44f0a80)] public static void Setup(Sequence s) { s.autoKill=DOTween.defaultAutoKill;s.isRecyclable=DOTween.defaultRecyclable;s.isPlaying=DOTween.defaultAutoPlay==AutoPlay.All||DOTween.defaultAutoPlay==AutoPlay.AutoPlaySequences;s.loopType=DOTween.defaultLoopType;s.easeType=Ease.Linear;s.easeOvershootOrAmplitude=DOTween.defaultEaseOvershootOrAmplitude;s.easePeriod=DOTween.defaultEasePeriod; }
    [Rva(0x44f0450)] public static bool DoStartup(Sequence s) { int n=s._sequencedObjs.Count;if(s.sequencedTweens.Count==0 && n==0 && !IsAnyCallbackSet(s))return false;
        s.startupDone=true;s.fullDuration=s.loops>-1?s.loops*s.duration:float.PositiveInfinity;StableSortSequencedObjs(s._sequencedObjs);
        if(s.isRelative){int count=s.sequencedTweens.Count;for(int i=0;i<count;i++){var item=s.sequencedTweens[i];if(!s.isBlendable)item.isRelative=true;}}
        if(s.isInverted){for(int i=0;i<n;i++){var item=s._sequencedObjs[i];if(item.tweenType==TweenType.Tweener){var tw=(Tween)item;Core.TweenManager.Goto(tw,tw.loops*tw.duration,false,Core.Enums.UpdateMode.IgnoreOnComplete);tw.isInverted=true;}}}return true; }
    [Rva(0x44efb60)] public static bool DoApplyTween(Sequence s, float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode)
    {
        float position = s.position;
        if (s.isInverted) useInversePosition = !useInversePosition;
        if (s.easeType != Ease.Linear)
        {
            float duration = s.duration;
            prevPosition = Core.Easing.EaseManager.Evaluate(s.easeType, s.customEase, prevPosition, duration,
                s.easeOvershootOrAmplitude, s.easePeriod) * duration;
            duration = s.duration;
            position = Core.Easing.EaseManager.Evaluate(s.easeType, s.customEase, position, duration,
                s.easeOvershootOrAmplitude, s.easePeriod) * duration;
        }

        bool prevPosIsInverse = (s.loops == -1 || s.loops > 1) && s.loopType == LoopType.Yoyo
            && (prevPosition < s.duration ? prevCompletedLoops % 2 != 0 : prevCompletedLoops % 2 == 0);
        if (s.isBackwards) prevPosIsInverse = !prevPosIsInverse;
        if (s.isInverted) prevPosIsInverse = !prevPosIsInverse;

        float fromPos;
        if (newCompletedSteps > 0 && updateMode == Core.Enums.UpdateMode.Update)
        {
            int completedLoops = s.completedLoops;
            float savedPosition = s.position;
            float cycleFrom = prevPosition;
            float cycleTo = 0f;
            for (int step = 0; step < newCompletedSteps; ++step)
            {
                if (step != 0) cycleFrom = cycleTo;
                else if (prevPosIsInverse && !s.isBackwards) cycleFrom = s.duration - cycleFrom;
                cycleTo = prevPosIsInverse ? 0f : s.duration;
                if (ApplyInternalCycle(s, cycleFrom, cycleTo, Core.Enums.UpdateMode.Update,
                    useInversePosition, prevPosIsInverse, true)) return true;
                if ((s.loops == -1 || s.loops > 1) && s.loopType == LoopType.Yoyo)
                    prevPosIsInverse = !prevPosIsInverse;
            }
            if (completedLoops != s.completedLoops || MathF.Abs(savedPosition - s.position) > float.Epsilon)
                return !s.active;
            if (s.isComplete && newCompletedSteps == 1) return false;
            if (!s.isComplete)
            {
                fromPos = useInversePosition ? s.duration : 0f;
                if (s.loopType == LoopType.Restart && cycleTo > 0f)
                    ApplyInternalCycle(s, s.duration, 0f, Core.Enums.UpdateMode.Goto, false, false, false);
            }
            else fromPos = useInversePosition ? s.duration - prevPosition : prevPosition;
        }
        else
        {
            if (newCompletedSteps > 0 && (s.loops == -1 || s.loops > 1) && s.loopType == LoopType.Yoyo
                && (newCompletedSteps & 1) != 0)
            {
                prevPosition = s.duration - prevPosition;
                prevPosIsInverse = !prevPosIsInverse;
            }
            fromPos = useInversePosition ? s.duration - prevPosition : prevPosition;
        }
        float toPos = useInversePosition ? s.duration - position : position;
        return ApplyInternalCycle(s, fromPos, toPos, updateMode, useInversePosition, prevPosIsInverse, false);
    }
    [Rva(0x44ef310)] public static bool ApplyInternalCycle(Sequence s, float fromPos, float toPos, DG.Tweening.Core.Enums.UpdateMode updateMode, bool useInverse, bool prevPosIsInverse, bool multiCycleStep)
    {
        bool wasPlaying = s.isPlaying;
        bool backwards = fromPos > toPos;
        int count = s._sequencedObjs.Count;
        int step = backwards ? -1 : 1;
        for (int i = backwards ? count - 1 : 0; backwards ? i >= 0 : i < count; i += step)
        {
            if (!s.active) return true;
            if (wasPlaying && !s.isPlaying) return false;
            var item = s._sequencedObjs[i];
            if (backwards)
            {
                if (toPos > item.sequencedEndPosition || item.sequencedPosition > fromPos) continue;
            }
            else
            {
                if (item.sequencedPosition > toPos
                    || (item.sequencedPosition > 0f && fromPos >= item.sequencedEndPosition)
                    || (item.sequencedPosition <= 0f && fromPos > item.sequencedEndPosition)) continue;
            }
            if (item.tweenType == TweenType.Callback)
            {
                if (updateMode == Core.Enums.UpdateMode.Update
                    && (backwards ? prevPosIsInverse : !prevPosIsInverse && s.isBackwards == useInverse))
                    OnTweenCallback(item.onStart, s);
                continue;
            }

            float tweenPosition = toPos - item.sequencedPosition;
            if (tweenPosition < 0f) tweenPosition = 0f;
            var tween = (Tween)item;
            if (backwards)
            {
                if (!tween.startupDone) continue;
            }
            else if (toPos >= item.sequencedEndPosition)
            {
                if (!tween.startupDone) Core.TweenManager.ForceInit(tween, true);
                if (tween.fullDuration > tweenPosition) tweenPosition = tween.fullDuration;
            }
            tween.isBackwards = backwards;
            if (s.isInverted) tweenPosition = tween.fullDuration - tweenPosition;
            if (Core.TweenManager.Goto(tween, tweenPosition, false, updateMode))
            {
                if (DOTween.nestedTweenFailureBehaviour == Core.Enums.NestedTweenFailureBehaviour.KillWholeSequence)
                    return true;
                if (s.sequencedTweens.Count == 1 && s._sequencedObjs.Count == 1 && !IsAnyCallbackSet(s))
                    return true;
                Core.TweenManager.Despawn(tween, false);
                s._sequencedObjs.RemoveAt(i);
                s.sequencedTweens.Remove(tween);
                // 0x44efa6e also decrements the reverse index before the normal loop step.
                --i;
                if (!backwards) --count;
            }
            else if (multiCycleStep && tween.tweenType == TweenType.Sequence)
            {
                if (s.position <= 0f && s.completedLoops == 0)
                {
                    tween.position = 0f;
                    continue;
                }
                bool toStart = s.completedLoops == 0
                    || (s.isBackwards == backwards && (s.completedLoops < s.loops || s.loops == -1));
                if (tween.isBackwards) toStart = !toStart;
                if (useInverse) toStart = !toStart;
                if (s.isBackwards && !useInverse && !prevPosIsInverse) toStart = !toStart;
                tween.position = toStart ? 0f : tween.duration;
            }
        }
        return false;
    }
    [Rva(0x44f0bb0)] public static void StableSortSequencedObjs(List<DG.Tweening.Core.ABSSequentiable> list) { int n=list.Count;for(int i=1;i<n;i++){var item=list[i];int j=i;while(j>0 && list[j-1].sequencedPosition>item.sequencedPosition){list[j]=list[j-1];j--;}list[j]=item;} }
    [Rva(0x44f0800)] public static bool IsAnyCallbackSet(Sequence s) { return s.onComplete!=null||s.onKill!=null||s.onPause!=null||s.onPlay!=null||s.onRewind!=null||s.onStart!=null||s.onStepComplete!=null||s.onUpdate!=null; }
}
