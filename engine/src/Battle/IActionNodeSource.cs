using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IActionNodeSource
{
    void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results);
}
