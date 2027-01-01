using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCreateCardBuffToHand : BaseCreateCardBuff
    {
        public ActionTargetType _target;
        public bool _donotInheritBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x10cfc80)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10cf890)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cf890); }
        [Rva(0x10cfc20)] public AutoChessCreateCardBuffToHand() { throw new NoImpl(0x10cfc20); }
    }
}
