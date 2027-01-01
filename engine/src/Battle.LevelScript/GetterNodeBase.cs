using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class GetterNodeBase : LevelScriptNodeBase
{
    [Rva(0xd6d5c0)] public virtual void CollectParams(ref List<IParamBindable> paramList) { }
    [Rva(0xd6f2b0)] public GetterNodeBase() { throw new NoImpl(0xd6f2b0); }
}
