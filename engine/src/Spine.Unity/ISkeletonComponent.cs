using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial interface ISkeletonComponent
{
    SkeletonDataAsset SkeletonDataAsset { get; }
    Skeleton Skeleton { get; }
}
