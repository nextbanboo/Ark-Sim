using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ThreeFaceAnimator : CharacterAnimator
{
    public FaceConfiguration _down;
    public bool _enableAnimationFaceFallback;
    public bool _enableFaceAnimNameReplace;
    public FaceAnimNameReplace[] _faceAnimNameReplaces;
    public Dictionary<string, FaceAnimNameReplace> m_faceAnimNameReplaceDict;

    public FaceConfiguration down
    {
        [Rva(0x64d950)] get { return _down; }
    }
    public override Color color
    {
        [Rva(0x64d8d0)] get { return m_color; }
        [Rva(0x64da20)] set { if(lockColor)return;m_color=value;base.color=value;Spine.Unity.SkeletonExtensions.SetColor(_down.skeleton.skeleton,value); }
    }
    public override bool faceToDown
    {
        [Rva(0x64d9b0)] get { return activeFace==_down; }
    }
    [Rva(0x64c160)] public override void Init(Unit host) { _SwapConfiguration(_down,back,false,true);_SwapConfiguration(front,_down,false,true);Init_Base_SpineAnimator(host);InitSkeletonAnimation(front.skeleton);InitSkeletonAnimation(back.skeleton);InitSkeletonAnimation(_down.skeleton); }
    [Rva(0x64c020)] public override string GetFaceKey(IFaceConfiguration faceConfig) { return faceConfig==_down?"Down":faceConfig==_front?"Front":faceConfig==_back?"Back":null; }
    [Rva(0x64bf70)] public override IFaceConfiguration GetFaceConfiguration(string faceKey) { return string.Equals(faceKey,"Down")?_down:string.Equals(faceKey,"Front")?_front:string.Equals(faceKey,"Back")?_back:null; }
    [Rva(0x64c2a0)] public override void OnReset(UnitAnimator old) { base.OnReset(old);var s=GetSkeletonOrNull(old);if(_down.skeleton!=s)ResetSkeletonToDefaultPose(_down.skeleton); }
    [Rva(0x64c3a0)] public override float PlayAnimationInternal(string animKey, bool forceFromStart, float speed) { if(!_enableAnimationFaceFallback){if(GetAnimationData(animKey,true)==null){if(m_activeFace==_back)(host as Character).FaceToFront(true,false);else (host as Character).FaceToBack(true,false);if(GetAnimationData(animKey,false)==null){DLog.LogError("There is no animation data for "+animKey+" in "+host.name);return 0f;}}return PlayAnimation(GetAnimationData(animKey,false),forceFromStart,speed);}var was=activeFace;if(GetAnimationData(animKey,false)==null){var c=host as Character;bool found=false;if(was!=_down){c.FaceToFront(true,false);found=GetAnimationData(animKey,false)!=null;}if(!found&&was!=front){c.FaceTo(SharedConsts.FOUR_WAYS[(int)faceLOrR],true,false);found=GetAnimationData(animKey,false)!=null;}if(!found&&was!=back){c.FaceToBack(true,false);found=GetAnimationData(animKey,false)!=null;}if(!found){DLog.LogError("There is no animation data for "+animKey+" in "+host.name);return 0f;}}return base.PlayAnimationInternal(animKey,forceFromStart,speed); }
    [Rva(0x64d750)] public override void _SetFourDirection(SharedConsts.Direction lOrR, SharedConsts.Direction uOrD) { SetLeftOrRight(lOrR);_SwapConfiguration((int)uOrD==0?back:(int)uOrD==2?_down:front,activeFace,true,false); }
    [Rva(0x64bb00)] public override void DoUpdateFaceSign(int faceSign) { base.DoUpdateFaceSign(faceSign);var t=_down.skeleton.transform;var e=t.localEulerAngles;t.localEulerAngles=new Vector3(e.x,(float)(faceSign>>0x1f&0xb4),e.z); }
    [Rva(0x64bc40)] public override void ForEachSkeleton(Action<Spine.Unity.SkeletonAnimation> func) { base.ForEachSkeleton(func);if(_down!=null)func(_down.skeleton); }
    [Rva(0x64bba0)] public override void ForEachFaceConfiguration(Action<IFaceConfiguration> func) { base.ForEachFaceConfiguration(func);if(_down!=null)func(_down); }
    [Rva(0x64cbc0)] public override bool TryGetSpinePrefix(out string prefix) { if(useNewSpineFormat){string n=skeleton.name;if(string.Equals(n,"Front")){prefix="F_";return true;}if(string.Equals(n,"Back")){prefix="B_";return true;}if(string.Equals(n,"Down")){prefix="D_";return true;}}prefix=null;return false; }
    [Rva(0x64c770)] public override string ReplaceAnimNameForActiveFace(string animName) { return GetAnimNameForFace(animName,activeFace); }
    [Rva(0x64bcf0)] public override string GetAnimNameForFace(string animName, IFaceConfiguration face) { if(!_enableFaceAnimNameReplace||string.IsNullOrEmpty(animName))return animName;_InitFaceAnimNameReplaceDictIfNot();if(!m_faceAnimNameReplaceDict.TryGetValue(animName,out var pair))return animName;string want=face==back?pair.backAnimName:face==_down?pair.downAnimName:pair.animName;return _HasAnimation((face as FaceConfiguration)?.skeleton,want)?want:pair.animName; }
    [Rva(0x64c0c0)] public override string GetSyncTargetAnimName(string fromAnimName) { return ReplaceAnimNameForActiveFace(fromAnimName); }
    [Rva(0x64d530)] public void _InitFaceAnimNameReplaceDictIfNot() { if(m_faceAnimNameReplaceDict!=null||(_faceAnimNameReplaces?.Length??0)<=0)return;m_faceAnimNameReplaceDict=new Dictionary<string,FaceAnimNameReplace>();foreach(var r in _faceAnimNameReplaces){if(r==null||string.IsNullOrEmpty(r.animName))continue;m_faceAnimNameReplaceDict[r.animName]=r;if(!string.IsNullOrEmpty(r.backAnimName))m_faceAnimNameReplaceDict[r.backAnimName]=r;if(!string.IsNullOrEmpty(r.downAnimName))m_faceAnimNameReplaceDict[r.downAnimName]=r;} }
    [Rva(0x64d3d0)] public static bool _HasAnimation(Spine.Unity.SkeletonAnimation skeletonAnimation, string animName) { if(skeletonAnimation==null||string.IsNullOrEmpty(animName))return false;Spine.SkeletonData data;if(skeletonAnimation.Skeleton==null){if(skeletonAnimation.skeletonDataAsset==null)return false;data=skeletonAnimation.skeletonDataAsset.GetSkeletonData(true);}else data=skeletonAnimation.Skeleton.data;return data!=null&&data.FindAnimation(animName)!=null; }
    [Rva(0x64c820)] public override void ReplaceShader() { base.ReplaceShader();if(_down.renderer!=null){ResetSkeletonAtlasShaders(_down.skeleton);ReplaceSkeletonAtlasShaders(_down);} }
    [Rva(0x64c920)] public override void SetSpineSkinInternal(SpineSkinData data) { throw new NoImpl(0x64c920); }
    [Rva(0x64d050)] [Visual] public override void UpdateSpineSkinData() { }
    [Rva(0x64d830)] public ThreeFaceAnimator() { throw new NoImpl(0x64d830); }

    public partial class FaceAnimNameReplace
    {
        public string animName;
        public string backAnimName;
        public string downAnimName;

        [Rva(0x52acc0)] public FaceAnimNameReplace() { throw new NoImpl(0x52acc0); }
    }
}
