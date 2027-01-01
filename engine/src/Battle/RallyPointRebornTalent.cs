using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RallyPointRebornTalent : Talent
{
    public Buff m_rebornBuff;

    public FP rebornProgress
    {
        [Rva(0xa05370)] get { throw new NoImpl(0xa05370); }
    }
    [Rva(0xa04fb0)] public override void DoAttach() { throw new NoImpl(0xa04fb0); }
    [Rva(0xa05190)] public void _FetchFirstPassiveBuffUids() { throw new NoImpl(0xa05190); }
    [Rva(0xa05310)] public RallyPointRebornTalent() { throw new NoImpl(0xa05310); }
}
