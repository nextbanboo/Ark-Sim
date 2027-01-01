using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxPerm
{
    public string topic;
    public PlayerSandboxTemplateData template;
    public bool isClose;
    public long loadTs;
    public string pin;
    public PlayerSandboxSummaryData summary;

    [Rva(0x225dda0)] public PlayerSandboxPerm() { throw new NoImpl(0x225dda0); }

    public partial class PlayerSandboxTemplateData
    {
        public ListDict<string, PlayerSandboxV2> sandboxV2TemplateData;
        public ListDict<string, PlayerSandboxV3> sandboxV3TemplateData;

        [Rva(0x225e090)] public PlayerSandboxTemplateData() { throw new NoImpl(0x225e090); }
    }

    public partial class PlayerSandboxSummaryData
    {
        public ListDict<string, PlayerSandboxV2Summary> sandboxV2SummaryData;
        public ListDict<string, PlayerSandboxV3Summary> sandboxV3SummaryData;

        [Rva(0x225dfc0)] public PlayerSandboxSummaryData() { throw new NoImpl(0x225dfc0); }
    }
}
