using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class SpineAnimatorBatchUpdater
{
    public static int PARALLEL_THRESHOLD;
    public static bool s_enabled;
    public static HashSet<Spine.Unity.SkeletonRenderer> s_registeredMeshes;
    public static List<PendingMesh> s_meshBuildList;
    public static List<SpineAnimator> s_pendingPose;
    public static List<FP> s_pendingPoseDelta;

    public static bool enabled
    {
        [Rva(0x6407a0)] [Visual] get { return default; }
        [Rva(0x6407f0)] [Visual] set { }
    }
    [Rva(0x63fdd0)] [Visual] public static void Register(Spine.Unity.SkeletonRenderer renderer) { }
    [Rva(0x6400f0)] [Visual] public static void Unregister(Spine.Unity.SkeletonRenderer renderer) { }
    [Rva(0x63fec0)] [Visual] public static bool TryDeferPose(SpineAnimator animator, FP deltaTime) { return default; }
    [Rva(0x63fb30)] [Visual] public static void FlushPose() { }
    [Rva(0x6401b0)] [Visual] public static void _ApplyPendingPose(int count) { }
    [Rva(0x63f4d0)] [Visual] public static void FlushMesh() { }
    [Rva(0x63f260)] [Visual] public static void Dispose() { }
    static SpineAnimatorBatchUpdater() { } // .cctor 0x640590: static data is imported from original memory

    public partial struct PendingMesh
    {
        public Spine.Unity.SkeletonRenderer renderer;
        public Spine.Unity.MeshRendererBuffers.SmartMesh smartMesh;
        public bool updateTriangles;

    }
}
