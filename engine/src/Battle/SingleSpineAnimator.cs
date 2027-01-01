using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SingleSpineAnimator : SpineAnimator, IFaceConfiguration
{
    public Spine.Unity.SkeletonAnimation _skeleton;
    public FaceSwitcher _faceSwitcher;
    public bool _neverImmediatelyFaceSwitcher;
    public Transform _muzzleTransform;
    public Transform _hitTransform;
    public Transform _headTransform;
    public Transform _shadowTransform;
    public Transform _specialPoint0;
    public Transform _specialPoint1;
    public Transform _specialPoint2;
    public Transform _specialPoint3;
    public Transform _specialPoint4;
    public Transform _specialPoint5;
    public Transform _specialPoint6;
    public Transform _specialPoint7;
    public Transform _specialPoint8;
    public Transform _specialPoint9;
    public Transform _specialPoint10;
    public Transform _specialPoint11;
    public Transform _specialPoint12;
    public Transform _specialPoint13;
    public Transform _specialPoint14;
    public Transform _specialPoint15;
    public Renderer m_renderer;
    public MeshFilter m_meshFilter;
    public Action<SharedConsts.Direction, SharedConsts.Direction> m_UpdateDir;

    public override Transform graphicTransform
    {
        [Rva(0x63e800)] get { return transform; }
    }
    public override Transform muzzleTransform
    {
        [Rva(0x63eba0)] get { return _muzzleTransform == null ? footTransform : _muzzleTransform; }
    }
    public override Transform hitTransform
    {
        [Rva(0x63e930)] get { return _hitTransform == null ? footTransform : _hitTransform; }
    }
    public override Transform footTransform
    {
        [Rva(0x63e790)] get { return _skeleton.transform; }
    }
    public override Transform headTransform
    {
        [Rva(0x63e860)] get { return _headTransform == null ? footTransform : _headTransform; }
    }
    public override Transform shadowTransform
    {
        [Rva(0x63ed40)] get { throw new NoImpl(0x63ed40); }
    }
    public override int faceSign
    {
        [Rva(0x63e670)] get
        {
            return _faceSwitcher != null ? _faceSwitcher.faceSign : base.faceSign;
        }
    }
    public override Spine.Unity.SkeletonAnimation skeleton
    {
        [Rva(0x63ee10)] get { return _skeleton; }
    }
    public override string bakedDataKey
    {
        [Rva(0x63e5f0)] get { throw new NoImpl(0x63e5f0); }
    }
    public override FaceSwitcher faceSwitcher
    {
        [Rva(0x63e730)] get { return _faceSwitcher; }
    }
    public Renderer renderer
    {
        [Rva(0x63ec70)] get { if (m_renderer == null) m_renderer = GetComponentInChildren<Renderer>(); return m_renderer; }
    }
    public override Renderer meshRenderer
    {
        [Rva(0x63ead0)] get { throw new NoImpl(0x63ead0); }
    }
    public override MeshFilter meshFilter
    {
        [Rva(0x63ea00)] get { throw new NoImpl(0x63ea00); }
    }
    [Rva(0x63ddb0)] public override void Init(Unit host)
    {
        base.Init(host);
        if (_hitTransform == null) _hitTransform = transform;
        if (_muzzleTransform == null) _muzzleTransform = transform;
        InitSkeletonAnimation(skeleton);
    }
    [Rva(0x63d980)] public override string GetFaceKey(IFaceConfiguration faceConfig) { return "Default"; }
    [Rva(0x63d910)] public override IFaceConfiguration GetFaceConfiguration(string faceKey) { throw new NoImpl(0x63d910); }
    [Rva(0x63d8b0)] public override IFaceConfiguration GetActiveFace() { return this; }
    [Rva(0x63e360)] public override void SyncFrom(UnitAnimator fromAnimator) { throw new NoImpl(0x63e360); }
    [Rva(0x63dae0)] public override Transform GetMountPoint(Entity.MountPointType mountPointType) { switch(mountPointType) { case Entity.MountPointType.FOOT: return footTransform; case Entity.MountPointType.HIT: return hitTransform; case Entity.MountPointType.MUZZLE: return muzzleTransform; case Entity.MountPointType.HEAD: return headTransform; case Entity.MountPointType.SPECIAL_0: return _specialPoint0; case Entity.MountPointType.SPECIAL_1: return _specialPoint1; case Entity.MountPointType.SPECIAL_2: return _specialPoint2; case Entity.MountPointType.SPECIAL_3: return _specialPoint3; case Entity.MountPointType.SPECIAL_4: return _specialPoint4; case Entity.MountPointType.SPECIAL_5: return _specialPoint5; case Entity.MountPointType.SPECIAL_6: return _specialPoint6; case Entity.MountPointType.SPECIAL_7: return _specialPoint7; case Entity.MountPointType.SPECIAL_8: return _specialPoint8; case Entity.MountPointType.SPECIAL_9: return _specialPoint9; case Entity.MountPointType.SPECIAL_10: return _specialPoint10; case Entity.MountPointType.SPECIAL_11: return _specialPoint11; case Entity.MountPointType.SPECIAL_12: return _specialPoint12; case Entity.MountPointType.SPECIAL_13: return _specialPoint13; case Entity.MountPointType.SPECIAL_14: return _specialPoint14; case Entity.MountPointType.SPECIAL_15: return _specialPoint15; default: return null; } }
    [Rva(0x63dd50)] public Spine.Unity.SkeletonAnimation GetSkeleton() { return _skeleton; }
    [Rva(0x63da00)] public Transform GetFaceMountPointTransform(Entity.MountPointType mountPointType) { throw new NoImpl(0x63da00); }
    [Rva(0x63e100)] public override void OnReset(UnitAnimator old) { base.OnReset(old); if (_faceSwitcher != null) _faceSwitcher.Reset(); var previous = GetSkeletonOrNull(old); if (skeleton != previous) ResetSkeletonToDefaultPose(skeleton); }
    [Rva(0x63df20)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { var dir=CalculateDirection(newDir,oldDir); if(dir != SharedConsts.Direction.RIGHT && dir != SharedConsts.Direction.LEFT) return; if (_faceSwitcher==null) {SetLeftOrRight(dir); return;} m_UpdateDir ??= _UpdateDirection; _faceSwitcher.StartSwitch(dir,dir,force && !_neverImmediatelyFaceSwitcher,isIdle,m_UpdateDir); }
    [Rva(0x63e270)] public override void ReplaceShader() { if(renderer!=null){ResetSkeletonAtlasShaders(skeleton); ReplaceSkeletonAtlasShaders(this);} }
    [Rva(0x63d6c0)] public override void DoUpdateFaceSign(int faceSign)
    {
        base.DoUpdateFaceSign(faceSign);
        FlipSkeletonAnimation(skeleton, faceSign);
    }
    [Rva(0x63d800)] public override void ForEachSkeleton(Action<Spine.Unity.SkeletonAnimation> func) { func(skeleton); }
    [Rva(0x63d770)] public override void ForEachFaceConfiguration(Action<IFaceConfiguration> func) { func(this); }
    [Rva(0x63e500)] public void _UpdateDirection(SharedConsts.Direction lOrR, SharedConsts.Direction fourDir) { SetLeftOrRight(lOrR); }
    [Rva(0x63e590)] public SingleSpineAnimator() { throw new NoImpl(0x63e590); }
}
