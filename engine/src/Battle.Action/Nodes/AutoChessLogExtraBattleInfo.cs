using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessLogExtraBattleInfo : ActionNode
    {
        public string _key;
        public ActionTargetType _targetType;
        public LogType _logType;

        public override SourceType allowedSource
        {
            [Rva(0x10d30a0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10d2e00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d2e00); }
        [Rva(0x10d3030)] public AutoChessLogExtraBattleInfo() { throw new NoImpl(0x10d3030); }

        public enum LogType
        {
            DEFAULT = 0,
            WITHOUT_INST_ID = 1,
        }
    }
}
