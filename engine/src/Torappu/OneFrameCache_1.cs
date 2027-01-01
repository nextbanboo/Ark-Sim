using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct OneFrameCache<T>
{
    public ulong m_frame;
    public T m_cache;

    public OneFrameCache(T cache) : this() { throw new NoImpl(0x0); }
    public bool TryGetCache(out T result) { if(m_frame==TimeManager.instance.frameCount){result=m_cache;return true;}result=default;return false; }
}
