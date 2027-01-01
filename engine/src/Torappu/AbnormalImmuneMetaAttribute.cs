using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AbnormalImmuneMetaAttribute : Attribute
{
    public AbnormalFlag AbnormalFlag;

    [Rva(0x52c1d0)] public AbnormalImmuneMetaAttribute() { throw new NoImpl(0x52c1d0); }
    [Rva(0x6174a0)] public AbnormalImmuneMetaAttribute(AbnormalFlag abnormalFlag) { throw new NoImpl(0x6174a0); }
}
