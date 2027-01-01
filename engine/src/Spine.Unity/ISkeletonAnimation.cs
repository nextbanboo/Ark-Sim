using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial interface ISkeletonAnimation
{
    event UpdateBonesDelegate UpdateLocal;
    event UpdateBonesDelegate UpdateWorld;
    event UpdateBonesDelegate UpdateComplete;

    Skeleton Skeleton { get; }
}
