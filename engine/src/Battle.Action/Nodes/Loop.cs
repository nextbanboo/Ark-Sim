using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Loop : ActionNode, IActionNodeSource
    {
        public ActionNode[] _loopBody;
        public int _loopCnt;
        public string _loopCntKey;
        public bool _useMappingList;
        public bool _stopWhenPreviousSucceed;
        public List<KeyMapping> _keyMappingList;

        public override SourceType allowedSource
        {
            [Rva(0x121bf30)] get { return SourceType.ALL; }
        }
        public bool useMappingList
        {
            [Rva(0x121bf90)] get { return _useMappingList; }
        }
        [Rva(0x121ba60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if (!useMappingList)
            {
                int n = blackboard.GetIntOrDefault(_loopCntKey, _loopCnt, true);
                for (int i = 0; i < n; i++) if (!_RunLoopActions(blackboard, sourceType, ref snapshot)) return false;
                return true;
            }
            for (int i = 0; i < (_keyMappingList?.Count ?? 0); i++)
            {
                foreach (var pair in _keyMappingList[i].mapping)
                {
                    if (!blackboard.TryGetInternalData(pair.source, out var d)) continue;
                    if (d.isNumericValue) blackboard.Assign(pair.target, d.value); else blackboard.Assign(pair.target, d.valueStr);
                }
                if (!_RunLoopActions(blackboard, sourceType, ref snapshot)) return false;
            }
            return true; }
        [Rva(0x121be30)] public bool _RunLoopActions(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return ActionUtil.RunActions(_loopBody, sourceType, blackboard, ref snapshot) != _stopWhenPreviousSucceed; }
        [Rva(0x121bdb0)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x121bdb0); }
        [Rva(0x121bed0)] public Loop() { throw new NoImpl(0x121bed0); }

        public partial struct KeyMapping
        {
            public List<KeyMappingPair> mapping;

        }

        public partial struct KeyMappingPair
        {
            public string source;
            public string target;

        }
    }
}
