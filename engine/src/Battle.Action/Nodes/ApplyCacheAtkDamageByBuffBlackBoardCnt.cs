using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyCacheAtkDamageByBuffBlackBoardCnt : ApplyDamage
    {
        public string _damageScaleKey;
        public string _buffCnt;
        public string _buffMaxCnt;
        public bool _forceDisplayDamageNum;

        public override SourceType allowedSource
        {
            [Rva(0x1153710)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1153130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1153130); }
        [Rva(0x1153630)] public ApplyCacheAtkDamageByBuffBlackBoardCnt() { throw new NoImpl(0x1153630); }
    }
}
