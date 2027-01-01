using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IFaceConfiguration
{
    Renderer renderer { get; }
    Spine.Unity.SkeletonAnimation GetSkeleton();
    Transform GetFaceMountPointTransform(Entity.MountPointType mountPointType);
}
