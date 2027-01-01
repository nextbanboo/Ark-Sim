using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public static partial class SkeletonExtensions
{
    public const float ByteToFloat = 0.00392156886f;

    [Rva(0x64826d0)] public static Color GetColor(Skeleton s) { return new Color(s.r, s.g, s.b, s.a); }
    [Rva(0x64826d0)] public static Color GetColor(RegionAttachment a) { throw new NoImpl(0x64826d0); }
    [Rva(0x6482700)] public static Color GetColor(MeshAttachment a) { throw new NoImpl(0x6482700); }
    [Rva(0x6482740)] public static Color GetColor(Slot s) { throw new NoImpl(0x6482740); }
    [Rva(0x64826a0)] public static Color GetColorTintBlack(Slot s) { throw new NoImpl(0x64826a0); }
    [Rva(0x6483340)] public static void SetColor(Skeleton skeleton, Color color) { skeleton.A = color.a; skeleton.R = color.r; skeleton.G = color.g; skeleton.B = color.b; }
    [Rva(0x6483370)] public static void SetColor(Skeleton skeleton, Color32 color) { throw new NoImpl(0x6483370); }
    [Rva(0x64834b0)] public static void SetColor(Slot slot, Color color) { slot.A = color.a; slot.R = color.r; slot.G = color.g; slot.B = color.b; }
    [Rva(0x64834e0)] public static void SetColor(Slot slot, Color32 color) { throw new NoImpl(0x64834e0); }
    [Rva(0x6483340)] public static void SetColor(RegionAttachment attachment, Color color) { throw new NoImpl(0x6483340); }
    [Rva(0x6483370)] public static void SetColor(RegionAttachment attachment, Color32 color) { throw new NoImpl(0x6483370); }
    [Rva(0x6483470)] public static void SetColor(MeshAttachment attachment, Color color) { throw new NoImpl(0x6483470); }
    [Rva(0x64833f0)] public static void SetColor(MeshAttachment attachment, Color32 color) { throw new NoImpl(0x64833f0); }
    [Rva(0x64835b0)] public static void SetLocalScale(Skeleton skeleton, Vector2 scale) { throw new NoImpl(0x64835b0); }
    [Rva(0x6482d90)] public static Matrix4x4 GetMatrix4x4(Bone bone) { throw new NoImpl(0x6482d90); }
    [Rva(0x6483560)] public static void SetLocalPosition(Bone bone, Vector2 position) { throw new NoImpl(0x6483560); }
    [Rva(0x6483590)] public static void SetLocalPosition(Bone bone, Vector3 position) { throw new NoImpl(0x6483590); }
    [Rva(0x6482770)] public static Vector2 GetLocalPosition(Bone bone) { throw new NoImpl(0x6482770); }
    [Rva(0x6482ea0)] public static Vector2 GetSkeletonSpacePosition(Bone bone) { throw new NoImpl(0x6482ea0); }
    [Rva(0x6482e50)] public static Vector2 GetSkeletonSpacePosition(Bone bone, Vector2 boneLocal) { throw new NoImpl(0x6482e50); }
    [Rva(0x6482fe0)] public static Vector3 GetWorldPosition(Bone bone, Transform spineGameObjectTransform) { throw new NoImpl(0x6482fe0); }
    [Rva(0x6482ed0)] public static Vector3 GetWorldPosition(Bone bone, Transform spineGameObjectTransform, float positionScale) { throw new NoImpl(0x6482ed0); }
    [Rva(0x6482df0)] public static Quaternion GetQuaternion(Bone bone) { throw new NoImpl(0x6482df0); }
    [Rva(0x64827a0)] public static Quaternion GetLocalQuaternion(Bone bone) { throw new NoImpl(0x64827a0); }
    [Rva(0x6482800)] public static Vector2 GetLocalScale(Skeleton skeleton) { throw new NoImpl(0x6482800); }
    [Rva(0x64830e0)] public static void GetWorldToLocalMatrix(Bone bone, out float ia, out float ib, out float ic, out float id) { throw new NoImpl(0x64830e0); }
    [Rva(0x6483680)] public static Vector2 WorldToLocal(Bone bone, Vector2 worldPosition) { throw new NoImpl(0x6483680); }
    [Rva(0x64835e0)] public static Vector2 SetPositionSkeletonSpace(Bone bone, Vector2 skeletonSpacePosition) { throw new NoImpl(0x64835e0); }
    [Rva(0x6482b80)] public static Material GetMaterial(Attachment a) { throw new NoImpl(0x6482b80); }
    [Rva(0x6482840)] public static Vector2[] GetLocalVertices(VertexAttachment va, Slot slot, Vector2[] buffer) { throw new NoImpl(0x6482840); }
    [Rva(0x6483170)] public static Vector2[] GetWorldVertices(VertexAttachment a, Slot slot, Vector2[] buffer) { throw new NoImpl(0x6483170); }
    [Rva(0x6482f40)] public static Vector3 GetWorldPosition(PointAttachment attachment, Slot slot, Transform spineGameObjectTransform) { throw new NoImpl(0x6482f40); }
    [Rva(0x6483050)] public static Vector3 GetWorldPosition(PointAttachment attachment, Bone bone, Transform spineGameObjectTransform) { throw new NoImpl(0x6483050); }
}
