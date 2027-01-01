using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface ISpecialAudioSignalSource
{
    void PreloadSpecialAudioSignals(string id, string tmplId, Action<string, string> preloader);
}
