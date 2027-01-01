using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessSkinTimeLimitInfo
{
    public string limitId;
    public string id;
    public long availStartTime;
    public long availEndTime;

    [Rva(0x52acc0)] public AutoChessSkinTimeLimitInfo() { }
}
