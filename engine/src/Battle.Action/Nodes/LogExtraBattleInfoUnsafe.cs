using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoUnsafe : ActionNode
    {
        public LogExtraBattleInfo.LogType _logType;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10ee090)] get { return SourceType.ALL; }
        }
        [Rva(0x10edec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10edec0); }
        [Rva(0x10ee030)] public LogExtraBattleInfoUnsafe() { throw new NoImpl(0x10ee030); }
    }
}
