using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class CameraEffect : Torappu.Fx.BasicEffect
{
    public Vector3 _spawnOffset;
    public float _maxLifeTime;

    [Rva(0x129d8b0)] [Visual] public void Init(Camera camera) { }
    [Rva(0x129da50)] [Visual] public IEnumerator _CheckIfAlive() { return default; }
    [Rva(0x129dad0)] [Visual] public CameraEffect() { }
}
