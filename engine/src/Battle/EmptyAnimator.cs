using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EmptyAnimator : UnitAnimator
{
    public Transform _hitTransform;
    public Transform _headTransform;
    public Transform _muzzle;
    public List<string> _effectWhiteList;
    public Transform _specialPoint0;
    public Transform _specialPoint1;
    public CharacterSkinHooker m_skinHooker;

    public override Color color
    {
        [Rva(0x625f30)] get { return new Color(1f,1f,1f,1f); }
        [Rva(0x6264c0)] set { }
    }
    public override int faceSign
    {
        [Rva(0x6260d0)] get { return 1; }
    }
    public bool enableWhiteList
    {
        [Rva(0x626010)] get { return _effectWhiteList!=null&&_effectWhiteList.Count>0; }
    }
    public List<string> effectWhiteList
    {
        [Rva(0x625fb0)] get { return _effectWhiteList; }
    }
    public override Transform graphicTransform
    {
        [Rva(0x626190)] get { return transform; }
    }
    public override Transform muzzleTransform
    {
        [Rva(0x626350)] get { return _muzzle==null?transform:_muzzle; }
    }
    public override Transform hitTransform
    {
        [Rva(0x6262a0)] get { return _hitTransform!=null?_hitTransform:transform; }
    }
    public override Transform footTransform
    {
        [Rva(0x626130)] get { return transform; }
    }
    public override Transform headTransform
    {
        [Rva(0x6261f0)] get { return _headTransform!=null?_headTransform:transform; }
    }
    public override Transform shadowTransform
    {
        [Rva(0x626400)] get { return transform; }
    }
    public override CharacterSkinHooker skinHooker
    {
        [Rva(0x626460)] get { return m_skinHooker; }
    }
    [Rva(0x6256a0)] public override void Awake() { base.Awake();m_skinHooker=GetComponent<CharacterSkinHooker>(); }
    [Rva(0x625ba0)] public override void Stop() { }
    [Rva(0x625b10)] public override float PlayAnimationInternal(string animKey, bool forceFromStart, float speed) { return 0f; }
    [Rva(0x625730)] public override bool ContainsAnimationInternal(string animKey, bool allowEmpty) { return false; }
    [Rva(0x6257c0)] public override bool GetAnimationTimeInternal(string animKey, out float time) { time=0f;return false; }
    [Rva(0x625850)] public override bool GetAnimationTimeInternal(string animKey, out float time, out float speed) { time=0f;speed=1f;return false; }
    [Rva(0x625a10)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { }
    [Rva(0x625ab0)] public override void OnTakeDamage(ref Modifier modifier) { }
    [Rva(0x6258f0)] public override CurrentAniState GetCurrentAniState() { return default; }
    [Rva(0x625c00)] public override bool TryHookEffect(string originEffectKey, out string newEffectKey) { if(m_skinHooker!=null&&m_skinHooker.TryHookEffect(originEffectKey,out newEffectKey))return true;newEffectKey=null;return false; }
    [Rva(0x625d20)] public override bool TryIgnoreEffect(string originEffectKey) { return enableWhiteList&&!string.IsNullOrEmpty(originEffectKey)&&!_effectWhiteList.Contains(originEffectKey); }
    [Rva(0x625970)] public override Transform GetMountPoint(Entity.MountPointType mountPointType) { return (int)mountPointType==5?_specialPoint0:(int)mountPointType==6?_specialPoint1:null; }
    [Rva(0x625ed0)] public EmptyAnimator() {  }
}
