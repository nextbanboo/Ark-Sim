using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface ITileListener
{
    void OnLocatedCharacterUpdate(Character character);
    void OnEntityEnter(Entity entity);
    void OnEntityLeave(Entity entity);
}
