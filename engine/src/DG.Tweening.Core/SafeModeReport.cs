using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public partial struct SafeModeReport
{
    public int totMissingTargetOrFieldErrors { get; set; }
    public int totCallbackErrors { get; set; }
    public int totStartupErrors { get; set; }
    public int totUnsetErrors { get; set; }
    [Rva(0x4525bc0)] public void Add(SafeModeReportType type) { throw new NoImpl(0x4525bc0); }
    [Rva(0x4525be0)] public int GetTotErrors() { throw new NoImpl(0x4525be0); }

    public enum SafeModeReportType
    {
        Unset = 0,
        TargetOrFieldMissing = 1,
        Callback = 2,
        StartupFailure = 3,
    }
}
