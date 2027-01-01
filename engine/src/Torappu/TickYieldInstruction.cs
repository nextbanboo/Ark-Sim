using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TickYieldInstruction
{
    public TickFunction m_tickFunc;
    public bool m_keepWaiting;

    public Component host { get; set; }
    public Options options { get; set; }
    [Rva(0x6a4e7e0)] public TickYieldInstruction(Component host, Options options) { throw new NoImpl(0x6a4e7e0); }
    [Rva(0x5308d0)] public void TimeManagerOnly_SetTickFunc(TickFunction tickFunction) { throw new NoImpl(0x5308d0); }
    [Rva(0x6a4e720)] public void TimeManagerOnly_OnTick(float timeDelta) { throw new NoImpl(0x6a4e720); }
    protected TickYieldInstruction() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Options
    {
        public bool ignoreHost;
        public TickGroupType tickGroup;
        public Func<float, bool> yieldFunc;

    }
}
