using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Ray : IFormattable
{
    public Vector3 m_Origin;
    public Vector3 m_Direction;

    public Vector3 origin
    {
        [Rva(0x6e75950)] get { throw new NoImpl(0x6e75950); }
        [Rva(0x75f420)] set { throw new NoImpl(0x75f420); }
    }
    public Vector3 direction
    {
        [Rva(0x6e75930)] get { throw new NoImpl(0x6e75930); }
        [Rva(0x6eabcd0)] set { throw new NoImpl(0x6eabcd0); }
    }
    [Rva(0x6eabc70)] public Ray(Vector3 origin, Vector3 direction) : this() { throw new NoImpl(0x6eabc70); }
    [Rva(0x6eaba40)] public Vector3 GetPoint(float distance) { throw new NoImpl(0x6eaba40); }
    [Rva(0x6eaba90)] public override string ToString() { throw new NoImpl(0x6eaba90); }
    [Rva(0x6eabc60)] public string ToString(string format) { throw new NoImpl(0x6eabc60); }
    [Rva(0x6eabaa0)] public string ToString(string format, IFormatProvider formatProvider) { throw new NoImpl(0x6eabaa0); }
}
