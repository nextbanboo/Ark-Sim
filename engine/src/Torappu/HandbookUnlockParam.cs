using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookUnlockParam
{
    public DataUnlockType unlockType;
    public string unlockParam1;
    public string unlockParam2;
    public string unlockParam3;

    [Rva(0x246e320)] public HandbookUnlockParam() { throw new NoImpl(0x246e320); }
}
