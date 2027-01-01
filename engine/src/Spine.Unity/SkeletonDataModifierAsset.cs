using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public abstract partial class SkeletonDataModifierAsset : ScriptableObject
{
    public abstract void Apply(SkeletonData skeletonData);
    [Rva(0x536730)] public SkeletonDataModifierAsset() { throw new NoImpl(0x536730); }
}
