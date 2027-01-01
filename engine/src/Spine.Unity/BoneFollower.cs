using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class BoneFollower : MonoBehaviour
{
    public SkeletonRenderer skeletonRenderer;
    public string boneName;
    public bool followXYPosition;
    public bool followZPosition;
    public bool followBoneRotation;
    public bool followSkeletonFlip;
    public bool followLocalScale;
    public bool useAppliedLocalScale;
    public AxisOrientation maintainedAxisOrientation;
    public bool initializeOnAwake;
    public bool valid;
    public Bone bone;
    public Transform skeletonTransform;
    public bool skeletonTransformIsParent;

    public bool EnableManualUpdate { get; set; }
    public SkeletonRenderer SkeletonRenderer
    {
        [Rva(0x523c40)] get { return skeletonRenderer; }
        [Rva(0x6463640)] set { throw new NoImpl(0x6463640); }
    }
    [Rva(0x6463540)] public bool SetBone(string name) { throw new NoImpl(0x6463540); }
    [Rva(0x6462ad0)] public void Awake() { if(initializeOnAwake)Initialize(); }
    [Rva(0x6463270)] public void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer) { Initialize(); }
    [Rva(0x6463280)] public void Initialize() { bone=null;valid=skeletonRenderer!=null && skeletonRenderer.valid;if(!valid)return;skeletonTransform=skeletonRenderer.transform;skeletonRenderer.OnRebuild-=HandleRebuildRenderer;skeletonRenderer.OnRebuild+=HandleRebuildRenderer;skeletonTransformIsParent=skeletonTransform==transform.parent;/* next the original finds the bone by name; bone poses are not computed here, so it is not looked up */ }
    [Rva(0x6463470)] public void OnDestroy() { throw new NoImpl(0x6463470); }
    bool _toPlace; void OnEnable() { _toPlace = true; } // Our addition: position it once when newly opened; those already open in a snapshot were placed by the original
    [Rva(0x6463460)] public void LateUpdate() { if (!EnableManualUpdate) DoLateUpdate(); }
    /// <summary>The original follows the bone every frame. Skeletal animation is not computed here, so it is placed once from the bone's setup pose. Bones such as the hit point never move and match the original; moving bones do not match, and facing is not followed</summary>
    [Rva(0x6462ae0)] public void DoLateUpdate()
    {
        if (!_toPlace || !valid) return; _toPlace = false; if (!skeletonTransformIsParent || !followXYPosition || skeletonRenderer.skeleton is not { data: { } data } sk) return;
        BoneData to = null; for (int i = 0; i < data.bones.Count; i++) if (data.bones.Items[i].name == boneName) { to = data.bones.Items[i]; break; }
        if (to == null || !World(to, sk, out var m)) return; transform.localPosition = new Vector3(m.x, m.y, followZPosition ? 0f : transform.localPosition.z);
    }
    struct Pose { public float a, b, c, d, x, y; }
    static float Cos(float deg) => (float)Math.Cos((double)(deg * 0.0174532924f)); static float Sin(float deg) => (float)Math.Sin((double)(deg * 0.0174532924f)); // MathUtils.CosDeg 0x643cda0, SinDeg 0x643d1e0
    /// <summary>Bone.UpdateWorldTransform 0x6438f60: root bones and normal inheritance only. Other inheritance modes are not implemented and return false</summary>
    static bool World(BoneData q, Skeleton sk, out Pose m)
    {
        m = default; float ry = q.rotation + 90f + q.shearY, la = Cos(q.rotation + q.shearX) * q.scaleX, lb = Cos(ry) * q.scaleY, lc = Sin(q.rotation + q.shearX) * q.scaleX, ld = Sin(ry) * q.scaleY;
        if (q.parent == null) { m = new Pose { a = la * sk.scaleX, b = lb * sk.scaleX, c = lc * sk.scaleY, d = ld * sk.scaleY, x = q.x * sk.scaleX + sk.x, y = q.y * sk.scaleY + sk.y }; return true; }
        if (q.transformMode != TransformMode.Normal || !World(q.parent, sk, out var p)) return false;
        m = new Pose { x = p.b * q.y + p.a * q.x + p.x, y = p.d * q.y + p.c * q.x + p.y, a = p.b * lc + p.a * la, b = p.b * ld + p.a * lb, c = p.d * lc + p.c * la, d = p.d * ld + p.c * lb }; return true;
    }
    [Rva(0x6463620)] public BoneFollower() { throw new NoImpl(0x6463620); }

    public enum AxisOrientation
    {
        XAxis = 1,
        YAxis = 2,
    }
}
