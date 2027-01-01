using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public partial interface ISandboxGameMode
{
    bool CheckHasResource(Entity entity, bool checkIsFull);
    bool CheckHasFoodBuff(Entity target);
}
