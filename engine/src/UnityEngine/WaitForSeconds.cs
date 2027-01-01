using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class WaitForSeconds : YieldInstruction
{
    public float m_Seconds;

    [Rva(0x5d74e40)] public WaitForSeconds(float seconds) { m_Seconds = seconds; }
    protected WaitForSeconds() { } // Placeholder: for subclasses and for loading snapshots
}
