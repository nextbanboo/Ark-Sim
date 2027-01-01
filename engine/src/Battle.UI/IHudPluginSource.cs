using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial interface IHudPluginSource
{
    void GatherHudPluginTypes(List<string> pluginNames);
}
