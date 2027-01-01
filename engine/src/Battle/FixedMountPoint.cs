using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FixedMountPoint : MonoBehaviour
{
    public GameObject _targetBone;
    public Animation _animation;
    public AnimationClip _clip;
    public float _snapshotTime;

    [Rva(0x75e960)] public FixedMountPoint() { throw new NoImpl(0x75e960); }
}
