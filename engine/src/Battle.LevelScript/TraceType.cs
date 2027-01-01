using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public enum TraceType
{
    None = 0,
    ActionEnter = 1,
    ActionExit = 2,
    ActionExecutor = 3,
    ActionLinkError = 4,
    HeaderProcess = 5,
}
