using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FollowOwner : Effect.Behaviour
{
    [Rva(0x12b5890)] [Visual] public void Update() { }
    [Rva(0x12b5960)] [Visual] public void _FollowEntity(Entity entity) { }
    [Rva(0x12b5db0)] [Visual] public FollowOwner() { }
}
