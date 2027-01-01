using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Resolution
{
    public int m_Width;
    public int m_Height;
    public int m_RefreshRate;

    public int width
    {
        [Rva(0x6e752e0)] [Visual] get { return default; }
        [Rva(0x875be0)] [Visual] set { }
    }
    public int height
    {
        [Rva(0x56b5740)] [Visual] get { return default; }
        [Rva(0x875bf0)] [Visual] set { }
    }
    public int refreshRate
    {
        [Rva(0x53fd5f0)] [Visual] get { return default; }
        [Rva(0x19da610)] [Visual] set { }
    }
    [Rva(0x6eb45a0)] [Visual] public override string ToString() { return default; }
}
