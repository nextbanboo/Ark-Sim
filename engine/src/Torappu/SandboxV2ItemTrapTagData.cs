using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ItemTrapTagData
{
    public SandboxV2ItemTrapTag tag;
    public string tagName;
    public string tagPic;
    public int sortId;

    [Rva(0x52acc0)] public SandboxV2ItemTrapTagData() { }
}
