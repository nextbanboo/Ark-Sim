using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoWithNoTarget : ActionNode
    {
        public LogExtraBattleInfo.LogType _logType;
        public string _key;
        public bool _loadKeyFromBlackBoard;
        public int _additionValue;

        public override SourceType allowedSource
        {
            [Rva(0x10ee780)] get { return SourceType.ALL; }
        }
        [Rva(0x10ee530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ee530); }
        [Rva(0x10ee710)] public LogExtraBattleInfoWithNoTarget() { throw new NoImpl(0x10ee710); }
    }
}
