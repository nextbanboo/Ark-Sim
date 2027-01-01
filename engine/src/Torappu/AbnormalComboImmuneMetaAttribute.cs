using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AbnormalComboImmuneMetaAttribute : Attribute
{
    public AbnormalCombo AbnormalCombo;

    [Rva(0x52c1d0)] public AbnormalComboImmuneMetaAttribute() { throw new NoImpl(0x52c1d0); }
    [Rva(0x6174a0)] public AbnormalComboImmuneMetaAttribute(AbnormalCombo abnormalCombo) { throw new NoImpl(0x6174a0); }
}
