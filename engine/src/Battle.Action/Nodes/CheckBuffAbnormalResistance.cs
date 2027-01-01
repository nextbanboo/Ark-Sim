using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuffAbnormalResistance : ActionNode
    {
        public BuffType _buffType;
        public AbnormalFlag _abnormalFlag;
        public float _threshold;

        public override SourceType allowedSource
        {
            [Rva(0x11f5f00)] get { return SourceType.ALL; }
        }
        [Rva(0x11f5d40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { Buff b;if(_buffType==BuffType.BUFF)b=snapshot.buff;else if(_buffType==BuffType.MAIN_BUFF)b=snapshot.mainBuff;else return false;if(b==null)return false;int i=Convert.ToInt32(_abnormalFlag);return ((b.abnormalResistanceMask>>(i&63))&1L)!=0 && b.GetAbnormalResistance(i)>(FP)_threshold; }
        [Rva(0x11f5e90)] public CheckBuffAbnormalResistance() { throw new NoImpl(0x11f5e90); }

        public enum BuffType
        {
            NONE = 0,
            BUFF = 1,
            MAIN_BUFF = 2,
        }
    }
}
