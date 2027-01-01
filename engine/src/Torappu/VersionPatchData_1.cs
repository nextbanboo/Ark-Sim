using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class VersionPatchData<T> : Dictionary<string, T>
{
    public VersionPatchData() { throw new NoImpl(0x0); }
    public VersionPatchData(IDictionary<string, T> dictionary) { throw new NoImpl(0x0); }
}
