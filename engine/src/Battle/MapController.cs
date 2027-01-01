using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MapController
{
    public Map m_map;

    public virtual MapTags tag
    {
        [Rva(0x77aa90)] get { throw new NoImpl(0x77aa90); }
    }
    public Map map
    {
        [Rva(0x77aa30)] get { return m_map; }
    }
    [Rva(0x77a9d0)] public MapController() { }
    [Rva(0x77a950)] public virtual void Init(Map battleMap) { m_map = battleMap; }
    [Rva(0x774e80)] public virtual void Reset() { }
}
