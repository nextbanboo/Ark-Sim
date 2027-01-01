using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TransformGroup : MonoBehaviour
{
    public Transform[] _transforms;

    [Rva(0xb82f50)] public Transform PickTransform() { throw new NoImpl(0xb82f50); }
    [Rva(0x52c1c0)] public TransformGroup() { }
}
