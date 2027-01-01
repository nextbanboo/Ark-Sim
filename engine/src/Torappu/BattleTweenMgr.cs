using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BattleTweenMgr
{
    public Torappu.ObjectPool.ObjectPool<Tween> m_tweenPool;
    public List<Tween> m_tweenList;

    [Rva(0x19c6900)] public BattleTweenMgr(int preloadSize) { m_tweenPool=new(__c.__9__3_0 ??= new Func<Tween>(__c.__9.__ctor_b__3_0),new ObjectPool.ObjectPool<Tween>.Options{preloadSize=preloadSize});m_tweenList=new(); }
    [Rva(0x19c6830)] public Tween To(FP startValue, Action<FP> func, FP endValue, FP duration) { var tw=m_tweenPool.Allocate();tw.Init(startValue,func,endValue,duration);m_tweenList.Add(tw);return tw; }
    [Rva(0x19c6630)] public Tween To(Vector2 startPos, Action<Vector2> func, Vector2 endPos, FP duration) { var tw=m_tweenPool.Allocate();tw.Init(startPos,func,endPos,duration);m_tweenList.Add(tw);return tw; }
    [Rva(0x19c64f0)] public void Tick(FP deltaTime) { int n=m_tweenList.Count;for(int i=0;i<n;i++){var t=m_tweenList[i];if(t!=null && t.isPlaying)t.Tick(deltaTime);}for(int i=m_tweenList.Count-1;i>=0;i--){var t=m_tweenList[i];if(t!=null && t.isStopped){m_tweenPool.Recycle(t);m_tweenList.RemoveAt(i);}} }
    [Rva(0x19c63e0)] public void Reset() { int n=m_tweenList.Count;for(int i=0;i<n;i++){var t=m_tweenList[i];if(t!=null)m_tweenPool.Recycle(t);}m_tweenList.Clear();m_tweenPool.Reset(); }
    protected BattleTweenMgr() { } // Placeholder: for subclasses and for loading snapshots

    public partial class Tween : ITweenHandler, Torappu.ObjectPool.IReusable
    {
        public Action<FP> m_onUpdate;
        public Action m_onKill;
        public FP m_startValue;
        public FP m_endValue;
        public FP m_duration;
        public FP m_timeScale;
        public EaseFunctions.Interpolator.EasingFunction m_easeFunc;
        public FP m_delayTime;
        public FP m_accumTime;
        public State m_state;
        public Vector2Bundle m_vec2Bundle;

        public bool isPlaying
        {
            [Rva(0x19d8320)] get { return m_state==State.PLAYING; }
        }
        public bool isStopped
        {
            [Rva(0x19d8330)] get { return m_state==State.STOPPED; }
        }
        public State state
        {
            [Rva(0x5a5190)] get { return m_state; }
            [Rva(0x19d8340)] set { if(m_state==value)return; m_state=value; if(value==State.STOPPED && m_onKill!=null) { m_onKill(); m_onKill=null; } }
        }
        public FP timeScale
        {
            [Rva(0x52cd20)] get { return m_timeScale; }
            [Rva(0x693a90)] set { m_timeScale=value; }
        }
        [Rva(0x19d7a70)] public void Init(FP startValue, Action<FP> func, FP endValue, FP duration) { m_onUpdate=func; m_duration=duration; m_startValue=startValue; m_endValue=endValue; m_timeScale=(FP)1; m_accumTime=(FP)0; m_delayTime=(FP)0; state=State.INITED; }
        [Rva(0x19d7b30)] public void Init(Vector2 startPos, Action<Vector2> func, Vector2 endPos, FP duration) { m_vec2Bundle??=new Vector2Bundle();m_vec2Bundle.onUpdate=func;m_vec2Bundle.startPos=startPos;m_vec2Bundle.endPos=endPos;Init((FP)0f,_Init_b__24_0,(FP)1f,duration); }
        [Rva(0x19d7ea0)] public void Tick(FP deltaTime) { if(m_state!=State.PLAYING)return;
        var step=deltaTime*m_timeScale;if(MathUtil.GT(m_delayTime,(FP)0)){
            m_delayTime=m_delayTime-step;if(!(m_delayTime<(FP)0))return;
            m_accumTime+=-m_delayTime;m_delayTime=(FP)0;
        }
        m_accumTime+=step;if(m_accumTime>=m_duration){_OnComplete();return;}
        FP val;if(m_easeFunc!=null){float start=m_startValue.AsFloat();float end=m_endValue.AsFloat();val=(FP)m_easeFunc(start,end,(m_accumTime/m_duration).AsFloat());}else val=TSMath.Lerp(m_startValue,m_endValue,m_accumTime/m_duration);
        m_onUpdate(val); }
        [Rva(0x19d7d40)] public void OnAllocate() { m_onUpdate=null; m_onKill=null; m_state=State.NONE; m_easeFunc=null; }
        [Rva(0x19d7d90)] public void OnRecycle() { m_state=State.NONE; }
        [Rva(0x19d7cc0)] public bool IsActive() { return m_state!=State.STOPPED; }
        [Rva(0x19d7cd0)] public void Kill(bool complete) { if(m_state==State.PLAYING && complete) _OnComplete(); state=State.STOPPED; }
        [Rva(0x19d7dc0)] public Tween Play() { if(m_state==State.INITED) { m_accumTime=(FP)0; state=State.PLAYING; m_onUpdate(m_startValue); } return this; }
        [Rva(0x19d7e50)] public Tween SetDelay(FP delay) { m_delayTime=delay; return this; }
        [Rva(0x19d7e60)] public Tween SetEase(EaseFunctions.Interpolator.EaseType easeType) { m_easeFunc=EaseFunctions.Interpolator.GetEasingFunction(easeType);return this; }
        [Rva(0x19d7da0)] public Tween OnStop(Action onKill) { m_onKill=onKill; return this; }
        [Rva(0x19d82a0)] public void _OnComplete() { m_accumTime=m_duration; m_onUpdate(m_endValue); state=State.STOPPED; }
        [Rva(0x52acc0)] public Tween() { /* Object base constructor. */ }
        [Rva(0x19d8190)] public void _Init_b__24_0(FP t) { var b=m_vec2Bundle;b.onUpdate(Vector2.Lerp(b.startPos,b.endPos,t.AsFloat())); }

        public enum State : byte
        {
            NONE = 0,
            INITED = 1,
            PLAYING = 2,
            STOPPED = 3,
        }

        public partial class Vector2Bundle
        {
            public Action<Vector2> onUpdate;
            public Vector2 startPos;
            public Vector2 endPos;

            [Rva(0x52acc0)] public Vector2Bundle() { /* Object base constructor. */ }
        }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Func<Tween> __9__3_0;

        static __c() { } // .cctor 0x19d84a0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x19d8450)] public Tween __ctor_b__3_0() { return new Tween(); }
    }
}
