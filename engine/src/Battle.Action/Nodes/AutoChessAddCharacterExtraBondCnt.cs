using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAddCharacterExtraBondCnt : ActionNode
    {
        public string _additionalExtraBondCntKey;
        public int _defaultAdditionalExtraBondCnt;
        public ActionTargetType _actionTargetType;
        public bool _isMinus;

        public override SourceType allowedSource
        {
            [Rva(0x10ca150)] get { return SourceType.ALL; }
        }
        [Rva(0x10c9ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c9ed0); }
        [Rva(0x10ca0f0)] public AutoChessAddCharacterExtraBondCnt() { throw new NoImpl(0x10ca0f0); }
    }
}
