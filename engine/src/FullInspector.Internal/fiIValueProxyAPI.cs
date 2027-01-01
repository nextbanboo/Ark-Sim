using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FullInspector.Internal;

public partial interface fiIValueProxyAPI
{
    object Value { get; set; }
    void SaveState();
    void LoadState();
}
