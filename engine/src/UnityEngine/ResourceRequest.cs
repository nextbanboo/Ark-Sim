using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class ResourceRequest : AsyncOperation
{
    public string m_Path;
    public Type m_Type;

    public Object asset
    {
        [Rva(0x6e8d570)] [Visual] get { return default; }
    }
    [Rva(0x6ec6460)] [Visual] public virtual Object GetResult() { return default; }
    [Rva(0x52c1d0)] [Visual] public ResourceRequest() { }
}
