using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetBuffLifeTimeAndRemainingTime : ActionNode
    {
        public BuffType _buffType;
        public string _lifeTimeKey;

        public override SourceType allowedSource
        {
            [Rva(0x1266370)] get { return SourceType.ALL; }
        }
        [Rva(0x1266190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=(int)_buffType==1?snapshot.buff:(int)_buffType==2?snapshot.mainBuff:null;if(b==null)return false;float a=blackboard.GetFloatOrDefault(_lifeTimeKey,0f,true);if(!(a>0f))return false;b.ForceSetLifeTimeAndRemainingTime_Unsafe((FP)a);return true; }
        [Rva(0x12662e0)] public SetBuffLifeTimeAndRemainingTime() { throw new NoImpl(0x12662e0); }

        public enum BuffType
        {
            NONE = 0,
            BUFF = 1,
            MAIN_BUFF = 2,
        }
    }
}
