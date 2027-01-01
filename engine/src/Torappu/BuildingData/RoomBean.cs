using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RoomBean<TParam> : IRoomBean where TParam : RoomBeanParam
    {
        public List<TParam> phases;

        public object GetPhaseParam(int level) { throw new NoImpl(0x0); }
        public RoomBean() { throw new NoImpl(0x0); }
    }
}
