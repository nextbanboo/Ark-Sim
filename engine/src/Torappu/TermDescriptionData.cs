using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TermDescriptionData
{
    public string termId;
    public string termName;
    public string description;

    [Rva(0x52acc0)] public TermDescriptionData() { }
}
