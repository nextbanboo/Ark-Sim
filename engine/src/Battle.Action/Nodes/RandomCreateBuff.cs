using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RandomCreateBuff : ActionNode, IBuffSource
    {
        public BuffPair[] _datas;
        public bool _buffWithWeight;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x1102630)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1102190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1102190); }
        [Rva(0x11024b0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11024b0); }
        [Rva(0x11025d0)] public RandomCreateBuff() { throw new NoImpl(0x11025d0); }

        public partial class BuffPair : IItemWithWeight
        {
            public BuffData buff;
            public ActionTargetType buffOwner;
            public float weight;
            public string weightKey;

            public float weightValue
            {
                [Rva(0x76b790)] get { return weight; }
            }
            [Rva(0x10f40f0)] public BuffPair() { throw new NoImpl(0x10f40f0); }
        }
    }
}
