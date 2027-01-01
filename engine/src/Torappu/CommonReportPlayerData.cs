using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CommonReportPlayerData
{
    public string id;
    public int sortId;
    public string txt;
    public string desc;

    [Rva(0x52acc0)] public CommonReportPlayerData() { }
}
