using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class FuncTimeBasedParamData
{
    public List<Blackboard.DataPair> data;
    public Blackboard m_blackboard;

    public Blackboard blackboard
    {
        [Rva(0xe3ba30)] get { throw new NoImpl(0xe3ba30); }
    }
    [Rva(0x52acc0)] public FuncTimeBasedParamData() { }
}
