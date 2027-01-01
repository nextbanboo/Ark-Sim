using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public enum ActionBlackboardKeySource
    {
        CONSTANT = 0,
        TARGET_INSTANCE_UID = 1,
    }
}
