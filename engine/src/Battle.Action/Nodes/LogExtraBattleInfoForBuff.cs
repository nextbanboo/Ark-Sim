using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForBuff : ActionNode
    {
        public InfoType _infoType;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ec970)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10ec6d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ec6d0); }
        [Rva(0x10ec910)] public LogExtraBattleInfoForBuff() { throw new NoImpl(0x10ec910); }

        public enum InfoType
        {
            EXISTING_TIME = 0,
        }
    }
}
