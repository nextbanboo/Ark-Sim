using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class NPCUnlock
{
    public DataUnlockType unLockType;
    public string unLockParam;
    public string unLockString;

    [Rva(0x24713d0)] public NPCUnlock() { throw new NoImpl(0x24713d0); }
}
