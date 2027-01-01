using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct LayerMask
{
    public int m_Mask;

    public int value
    {
        [Rva(0x6e752e0)] get { throw new NoImpl(0x6e752e0); }
        [Rva(0x875be0)] set { throw new NoImpl(0x875be0); }
    }
    [Rva(0x6ed4190)] public static implicit operator int(LayerMask mask) { throw new NoImpl(0x6ed4190); }
    [Rva(0x6ed4190)] public static implicit operator LayerMask(int intVal) { throw new NoImpl(0x6ed4190); }
    [Rva(0x6ed4150)] public static int NameToLayer(string layerName) { throw new NoImpl(0x6ed4150); }
    [Rva(0x6ed4060)] public static int GetMask(string[] layerNames) { throw new NoImpl(0x6ed4060); }
}
