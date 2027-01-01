using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CharacterAnimator : SpineAnimator
{
    public const float TOLERANCE_L_OR_R_DIRECTION = 0.200000003f;
    public const float ADDON_TO_L_OR_R_DIRECTION = 0.25f;
    public FaceSwitcher _faceSwitcher;
    public FaceConfiguration _front;
    public FaceConfiguration _back;
    public Transform _shadowTransform;
    public bool _useNewSpineFormat;
    public Vector3 _flyHitOffset;
    public bool m_forceFaceFront;
    public bool m_flyMountPointOffsetApplied;
    public Character m_cachedCharacter;
    public Action<SharedConsts.Direction, SharedConsts.Direction> m_SetForDir;
    public Color m_color;
    public FaceConfiguration m_activeFace;

    public override bool useNewSpineFormat
    {
        [Rva(0x6228a0)] get { return _useNewSpineFormat; }
    }
    public bool forceFaceFront
    {
        [Rva(0x622190)] get { return m_forceFaceFront; }
        [Rva(0x622a00)] set { m_forceFaceFront = value; }
    }
    public FaceConfiguration front
    {
        [Rva(0x6221f0)] get { return _front; }
    }
    public FaceConfiguration back
    {
        [Rva(0x621cf0)] get { return _back; }
    }
    public override Renderer meshRenderer
    {
        [Rva(0x622590)] get { throw new NoImpl(0x622590); }
    }
    public override MeshFilter meshFilter
    {
        [Rva(0x622490)] get { throw new NoImpl(0x622490); }
    }
    public override Color color
    {
        [Rva(0x621e30)] get { return m_color; }
        [Rva(0x622900)] set { if(lockColor)return;m_color=value;Spine.Unity.SkeletonExtensions.SetColor(_front.skeleton.skeleton,value);Spine.Unity.SkeletonExtensions.SetColor(_back.skeleton.skeleton,value); }
    }
    public override Transform graphicTransform
    {
        [Rva(0x622250)] get { return transform; }
    }
    public override Transform muzzleTransform
    {
        [Rva(0x622600)] get { return m_activeFace.muzzlaTransform==null ? footTransform : m_activeFace.muzzlaTransform; }
    }
    public override Transform hitTransform
    {
        [Rva(0x6223a0)] get { return m_activeFace.hitTransform==null ? footTransform : m_activeFace.hitTransform; }
    }
    public override Transform footTransform
    {
        [Rva(0x622110)] get { return m_activeFace.skeleton.transform; }
    }
    public override Transform headTransform
    {
        [Rva(0x6222b0)] get { return m_activeFace.headTransform==null ? footTransform : m_activeFace.headTransform; }
    }
    public override Transform shadowTransform
    {
        [Rva(0x6226f0)] get { throw new NoImpl(0x6226f0); }
    }
    public override bool faceToBack
    {
        [Rva(0x6220a0)] get { return m_activeFace==_back; }
    }
    public override int faceSign
    {
        [Rva(0x621f70)] get
        {
            return _faceSwitcher != null ? _faceSwitcher.faceSign : base.faceSign;
        }
    }
    public override SharedConsts.Direction faceLOrR
    {
        [Rva(0x621eb0)] get
        {
            return _faceSwitcher != null ? _faceSwitcher.currentLOrR : base.faceLOrR;
        }
    }
    public FaceConfiguration activeFace
    {
        [Rva(0x621c90)] get { return m_activeFace; }
    }
    public override Spine.Unity.SkeletonAnimation skeleton
    {
        [Rva(0x622830)] get { return m_activeFace.skeleton; }
    }
    public override string bakedDataKey
    {
        [Rva(0x621d50)] get { throw new NoImpl(0x621d50); }
    }
    public override FaceSwitcher faceSwitcher
    {
        [Rva(0x622040)] get { return _faceSwitcher; }
    }
    [Rva(0x61fb00)] public override void Init(Unit host) { m_flyMountPointOffsetApplied=false;m_cachedCharacter=host as Character;_SwapConfiguration(_front,_back,false,true);base.Init(host);InitSkeletonAnimation(_front.skeleton);InitSkeletonAnimation(_back.skeleton);_SetFlyMountPointOffset(false); }
    [Rva(0x61f550)] public override string GetFaceKey(IFaceConfiguration faceConfig) { return faceConfig==_front?"Front":faceConfig==_back?"Back":null; }
    [Rva(0x61f470)] public override IFaceConfiguration GetFaceConfiguration(string faceKey) { return string.Equals(faceKey,"Front")?_front:string.Equals(faceKey,"Back")?_back:null; }
    [Rva(0x61f410)] public override IFaceConfiguration GetActiveFace() { return m_activeFace; }
    [Rva(0x61fa80)] public void Init_Base_SpineAnimator(Unit host) { _InitSpine(host); }
    [Rva(0x61f600)] public override Transform GetMountPoint(Entity.MountPointType mountPointType) { switch(mountPointType){case Entity.MountPointType.FOOT:return footTransform;case Entity.MountPointType.HIT:return hitTransform;case Entity.MountPointType.MUZZLE:return muzzleTransform;case Entity.MountPointType.HEAD:return headTransform;case Entity.MountPointType.SPECIAL_0:return m_activeFace.specialPoint0;case Entity.MountPointType.SPECIAL_1:return m_activeFace.specialPoint1;case Entity.MountPointType.SPECIAL_2:return m_activeFace.specialPoint2;case Entity.MountPointType.SPECIAL_3:return m_activeFace.specialPoint3;case Entity.MountPointType.SPECIAL_4:return m_activeFace.specialPoint4;case Entity.MountPointType.SPECIAL_5:return m_activeFace.specialPoint5;case Entity.MountPointType.SPECIAL_6:return m_activeFace.specialPoint6;case Entity.MountPointType.SPECIAL_7:return m_activeFace.specialPoint7;case Entity.MountPointType.SPECIAL_8:return m_activeFace.specialPoint8;case Entity.MountPointType.SPECIAL_9:return m_activeFace.specialPoint9;case Entity.MountPointType.SPECIAL_10:return m_activeFace.specialPoint10;case Entity.MountPointType.SPECIAL_11:return m_activeFace.specialPoint11;case Entity.MountPointType.SPECIAL_12:return m_activeFace.specialPoint12;case Entity.MountPointType.SPECIAL_13:return m_activeFace.specialPoint13;case Entity.MountPointType.SPECIAL_14:return m_activeFace.specialPoint14;case Entity.MountPointType.SPECIAL_15:return m_activeFace.specialPoint15;case Entity.MountPointType.SPECIAL_16:return m_activeFace.specialPoint16;case Entity.MountPointType.SPECIAL_17:return m_activeFace.specialPoint17;case Entity.MountPointType.SPECIAL_18:return m_activeFace.specialPoint18;case Entity.MountPointType.SPECIAL_19:return m_activeFace.specialPoint19;case Entity.MountPointType.SPECIAL_20:return m_activeFace.specialPoint20;case Entity.MountPointType.SPECIAL_21:return m_activeFace.specialPoint21;case Entity.MountPointType.SPECIAL_22:return m_activeFace.specialPoint22;case Entity.MountPointType.SPECIAL_23:return m_activeFace.specialPoint23;default:return null;} }
    [Rva(0x620200)] public override void OnReset(UnitAnimator old) { m_cachedCharacter=host as Character;base.OnReset(old);if(_faceSwitcher!=null)_faceSwitcher.Reset();var y=GetSkeletonOrNull(old);if(_front.skeleton!=y)ResetSkeletonToDefaultPose(_front.skeleton);if(_back.skeleton!=y)ResetSkeletonToDefaultPose(_back.skeleton);_SetFlyMountPointOffset(false); }
    [Rva(0x620550)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);_SetFlyMountPointOffset(m_cachedCharacter!=null && (int)m_cachedCharacter.blockMode==1); }
    [Rva(0x620170)] public override void OnFinish() { _SetFlyMountPointOffset(false);m_cachedCharacter=null;base.OnFinish(); }
    [Rva(0x61fce0)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { var ud=MapUtil.ParseDirection(newDir,0.25f);var oldLR=faceLOrR;var lr=MapUtil.ParseDirection(newDir,0f);if(lr!=SharedConsts.Direction.LEFT && lr!=SharedConsts.Direction.RIGHT){lr=MathUtil.LT(newDir.x,-0.2f)?SharedConsts.Direction.LEFT:MathUtil.GT(newDir.x,0.2f)?SharedConsts.Direction.RIGHT:oldLR;}if(m_forceFaceFront)ud=lr;if(_faceSwitcher==null){_SetFourDirection(lr,ud);return;}m_SetForDir??=_SetFourDirection;_faceSwitcher.StartSwitch(lr,ud,force,isIdle,m_SetForDir); }
    [Rva(0x620650)] public override float PlayAnimationInternal(string animKey, bool forceFromStart, float speed) { if(GetAnimationData(animKey,false)==null){if(m_activeFace==_back)((Character)host).FaceToFront(true,false);else ((Character)host).FaceToBack(true,false);if(GetAnimationData(animKey,false)==null){DLog.LogError(string.Concat("There is no animation data for ",animKey," in ",host.name));return 0f;}}return base.PlayAnimationInternal(animKey,forceFromStart,speed); }
    [Rva(0x6209f0)] public override void SetSpineSkinInternal(SpineSkinData data) { throw new NoImpl(0x6209f0); }
    [Rva(0x621080)] public override void UpdateSpineSkinData() { foreach (var kv in m_spineSkinDataDict) { var d = kv.Value; foreach (var skin in d.skinPaths) if (front.skeleton.state.data.skeletonData.FindSkin(skin) == null) DLog.LogError(string.Format("No skin for {0} -> {1}", d.skinKey, skin)); } }
    [Rva(0x6208a0)] public override void ReplaceShader() { if(_front.renderer!=null){ResetSkeletonAtlasShaders(_front.skeleton);ReplaceSkeletonAtlasShaders(_front);} if(_back.renderer!=null){ResetSkeletonAtlasShaders(_back.skeleton);ReplaceSkeletonAtlasShaders(_back);} }
    [Rva(0x620f60)] public override void UpdateBaseline() { if(host!=null)SpineAnimatorRenderHelper.ApplyBaselineEffect(this,(float)host.graphicHeight,null,-1); }
    [Rva(0x61f1d0)] public override void DoUpdateFaceSign(int faceSign) { base.DoUpdateFaceSign(faceSign); FlipSkeletonAnimation(_front.skeleton,faceSign); FlipSkeletonAnimation(_back.skeleton,faceSign); }
    [Rva(0x61f350)] public override void ForEachSkeleton(Action<Spine.Unity.SkeletonAnimation> func) { if(_front!=null)func(_front.skeleton); if(_back!=null)func(_back.skeleton); }
    [Rva(0x61f290)] public override void ForEachFaceConfiguration(Action<IFaceConfiguration> func) { if(_front!=null)func(_front); if(_back!=null)func(_back); }
    [Rva(0x621370)] public SharedConsts.Direction _CalculateLOrRDirection(Vector2 newDir, SharedConsts.Direction defaultLOrR) { throw new NoImpl(0x621370); }
    [Rva(0x621890)] public virtual void _SetFourDirection(SharedConsts.Direction lOrR, SharedConsts.Direction uOrD) { SetLeftOrRight(lOrR); if(uOrD==SharedConsts.Direction.UP)_SwapConfiguration(_back,_front,true,false); else _SwapConfiguration(_front,_back,true,false); }
    [Rva(0x621970)] public void _SwapConfiguration(FaceConfiguration to, FaceConfiguration from, bool needSync, bool force) { if(!force && to==m_activeFace)return;bool sync=from.skeleton.gameObject.activeSelf && !to.skeleton.gameObject.activeSelf && needSync;to.skeleton.gameObject.SetActive(true);from.skeleton.gameObject.SetActive(false);m_activeFace=to;if(sync){SyncAnimationState(to,from);Spine.Unity.SkeletonExtensions.SetColor(to.skeleton.skeleton,m_color);MakeDisappearNextFrame(to.skeleton);}UpdateAnimationData(false); }
    [Rva(0x621730)] public void _SetFlyMountPointOffset(bool apply) { if(apply==m_flyMountPointOffsetApplied)return; var offset=apply?_flyHitOffset:-_flyHitOffset;_OffsetHitTransform(_front,offset);_OffsetHitTransform(_back,offset);m_flyMountPointOffsetApplied=apply; }
    [Rva(0x621610)] public void _SetFlyHitOffset(bool apply) { throw new NoImpl(0x621610); }
    [Rva(0x6214d0)] public static void _OffsetHitTransform(FaceConfiguration face, Vector3 offset) { if(face!=null && face.hitTransform!=null){var t=face.hitTransform;t.localPosition=offset+t.localPosition;} }
    [Rva(0x620c50)] public override bool TryGetSpinePrefix(out string prefix) { if(useNewSpineFormat){var s=skeleton.name;if(string.Equals(s,"Front")){prefix="F_";return true;}if(string.Equals(s,"Back")){prefix="B_";return true;}}prefix=null;return false; }
    [Rva(0x621c10)] public CharacterAnimator() { throw new NoImpl(0x621c10); }

    public partial class FaceConfiguration : IFaceConfiguration
    {
        public Spine.Unity.SkeletonAnimation skeleton;
        public Transform muzzlaTransform;
        public Transform hitTransform;
        public Transform headTransform;
        public Transform shadowTransform;
        public Transform specialPoint0;
        public Transform specialPoint1;
        public Transform specialPoint2;
        public Transform specialPoint3;
        public Transform specialPoint4;
        public Transform specialPoint5;
        public Transform specialPoint6;
        public Transform specialPoint7;
        public Transform specialPoint8;
        public Transform specialPoint9;
        public Transform specialPoint10;
        public Transform specialPoint11;
        public Transform specialPoint12;
        public Transform specialPoint13;
        public Transform specialPoint14;
        public Transform specialPoint15;
        public Transform specialPoint16;
        public Transform specialPoint17;
        public Transform specialPoint18;
        public Transform specialPoint19;
        public Transform specialPoint20;
        public Transform specialPoint21;
        public Transform specialPoint22;
        public Transform specialPoint23;
        public Renderer m_renderer;
        public MeshFilter m_meshFilter;

        public Renderer renderer
        {
            [Rva(0x6267d0)] get { if(m_renderer==null)m_renderer=skeleton.GetComponent<Renderer>();return m_renderer; }
        }
        public MeshFilter meshFilter
        {
            [Rva(0x626720)] get { throw new NoImpl(0x626720); }
        }
        [Rva(0x52e660)] public Spine.Unity.SkeletonAnimation GetSkeleton() { return skeleton; }
        [Rva(0x626530)] public Transform GetFaceMountPointTransform(Entity.MountPointType mountPointType) { throw new NoImpl(0x626530); }
        [Rva(0x52acc0)] public FaceConfiguration() { }
    }
}
