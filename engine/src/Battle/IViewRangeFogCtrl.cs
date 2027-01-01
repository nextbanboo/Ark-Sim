using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IViewRangeFogCtrl
{
    void InitExploreBitArray(out byte[] bytes);
    void SaveExplored();
}
