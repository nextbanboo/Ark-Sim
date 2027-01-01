using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IAudioSource
{
    void GatherAudio(List<string> results);
}
