using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GetComponentCache
{
    public GameObject m_cachedGameObject;
    public Dictionary<Type, Component> m_componentCache;

    [Rva(0x6a7a670)] public Component GetComponent(GameObject gameObject, Type componentType, out bool isNewlyFound) { throw new NoImpl(0x6a7a670); }
    public T GetComponent<T>(GameObject gameObject, out bool isNewlyFound) where T : Component { throw new NoImpl(0x0); }
    [Rva(0x6a7a5e0)] public void ClearCache() { throw new NoImpl(0x6a7a5e0); }
    [Rva(0x6a7a850)] public GetComponentCache() { throw new NoImpl(0x6a7a850); }
}
