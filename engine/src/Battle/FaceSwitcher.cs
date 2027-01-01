using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FaceSwitcher : MonoBehaviour
{
    public float _switchTime;
    public SharedConsts.Direction _defaultLOrR;
    public SharedConsts.Direction m_currentUOrD;
    public SharedConsts.Direction m_currentLOrR;
    public bool m_firstTouch;
    public ITweenHandler m_lastTween;

    public int faceSign
    {
        [Rva(0x627320)] get { return m_currentLOrR == SharedConsts.Direction.RIGHT ? 1 : -1; }
    }
    public SharedConsts.Direction currentLOrR
    {
        [Rva(0x537e40)] get { return m_currentLOrR; }
    }
    public UnitAnimator animator { get; set; }
    [Rva(0x626880)] public void Reset() { _KillLastTween(); var angles = transform.localEulerAngles; angles.y = 0f; transform.localEulerAngles = angles; m_currentUOrD=SharedConsts.Direction.LEFT; m_currentLOrR = _defaultLOrR == SharedConsts.Direction.RIGHT ? SharedConsts.Direction.RIGHT : SharedConsts.Direction.LEFT; m_firstTouch=true; }
    [Rva(0x626940)] public void StartSwitch(SharedConsts.Direction lOrR, SharedConsts.Direction fourDir, bool immediately, bool idle, Action<SharedConsts.Direction, SharedConsts.Direction> onSwitchFace) { if(immediately || m_firstTouch){_KillLastTween(); m_firstTouch=false; m_currentUOrD=fourDir==SharedConsts.Direction.UP ? SharedConsts.Direction.UP : SharedConsts.Direction.DOWN; m_currentLOrR=lOrR; onSwitchFace(lOrR,fourDir); return;} if(_TryUpdateDirection(lOrR,fourDir,idle,out var clockwise)) _DoSwitchFaceInternal(clockwise,onSwitchFace); }
    [Rva(0x627220)] public bool _TryUpdateDirection(SharedConsts.Direction lOrR, SharedConsts.Direction fourDir, bool idle, out bool clockwise) 
    {
        clockwise = MapUtil.CheckClockwise(m_currentUOrD, fourDir); if (lOrR == m_currentLOrR && fourDir == m_currentUOrD) return false; bool changed = false;
        const SharedConsts.Direction Up = (SharedConsts.Direction)0, Down = (SharedConsts.Direction)2;
        if (fourDir == Up && m_currentUOrD == Down) { m_currentUOrD = Up; changed = true; }
        else if (m_currentUOrD == Up && (idle ? fourDir != Up : fourDir == Down)) { m_currentUOrD = Down; changed = true; }
        if (lOrR != m_currentLOrR) { m_currentLOrR = lOrR; changed = true; }
        return changed;
    }
    [Rva(0x626a70)] public void _DoSwitchFaceInternal(bool clockwise, Action<SharedConsts.Direction, SharedConsts.Direction> onSwitchFace) { var d=new __c__DisplayClass18_0{onSwitchFace=onSwitchFace,__4__this=this};bool fast = BattleOptions.IS_LIMIT_FPS && (int)BattleController.instance.speedLevel >= 2; if(!BattleController.isDeterministic && fast){onSwitchFace(m_currentLOrR,m_currentUOrD);return;}_KillLastTween();var a=transform.localEulerAngles;d.originAngles=new Vector3(a.x,0f,a.z);var phase0=new Vector3(a.x,clockwise?90f:-90f,a.z);d.phase1Angles=new Vector3(a.x,clockwise?-90f:90f,a.z);if(BattleController.isDeterministic){_ = transform.localRotation;m_lastTween=new HardCoded_InternalSwitchAnimation_BattleTweenVersion(transform,(FP)_switchTime,phase0,d.phase1Angles,d.originAngles,new System.Action(d.__DoSwitchFaceInternal_b__2),new System.Action(d.__DoSwitchFaceInternal_b__3)).Play();}else{var seq=DG.Tweening.DOTween.Sequence();var t0=DG.Tweening.ShortcutExtensions.DOLocalRotate(transform,phase0,_switchTime*0.5f,(DG.Tweening.RotateMode)0);DG.Tweening.TweenSettingsExtensions.SetEase(t0,(DG.Tweening.Ease)1);DG.Tweening.TweenSettingsExtensions.OnComplete(t0,new DG.Tweening.TweenCallback(d.__DoSwitchFaceInternal_b__0));DG.Tweening.TweenSettingsExtensions.Append(seq,t0);var t1=DG.Tweening.ShortcutExtensions.DOLocalRotate(transform,d.originAngles,_switchTime*0.5f,(DG.Tweening.RotateMode)0);DG.Tweening.TweenSettingsExtensions.SetEase(t1,(DG.Tweening.Ease)1);DG.Tweening.TweenSettingsExtensions.OnComplete(t1,new DG.Tweening.TweenCallback(d.__DoSwitchFaceInternal_b__1));DG.Tweening.TweenSettingsExtensions.Append(seq,t1);m_lastTween=DOTweenWrapper.Wrap(BattleUtil.Deprecated_PlayTweenInBattle(seq));} }
    [Rva(0x627080)] public void _KillLastTween() { if(m_lastTween != null){m_lastTween.Kill(true);m_lastTween=null;} }
    [Rva(0x627300)] public FaceSwitcher() { _switchTime = 0.15f; _defaultLOrR = (SharedConsts.Direction)3; m_firstTouch = true; }

    public sealed partial class __c__DisplayClass18_0
    {
        public Action<SharedConsts.Direction, SharedConsts.Direction> onSwitchFace;
        public FaceSwitcher __4__this;
        public Vector3 phase1Angles;
        public Vector3 originAngles;

        [Rva(0x52acc0)] public __c__DisplayClass18_0() { }
        [Rva(0x632fb0)] public void __DoSwitchFaceInternal_b__2() { throw new NoImpl(0x632fb0); }
        [Rva(0x632ff0)] public void __DoSwitchFaceInternal_b__3() { throw new NoImpl(0x632ff0); }
        [Rva(0x632ec0)] public void __DoSwitchFaceInternal_b__0() { onSwitchFace(__4__this.m_currentLOrR,__4__this.m_currentUOrD); __4__this.transform.localEulerAngles=phase1Angles; }
        [Rva(0x632f40)] public void __DoSwitchFaceInternal_b__1() { __4__this.transform.localEulerAngles=originAngles; __4__this.m_lastTween=null; }
    }
}
