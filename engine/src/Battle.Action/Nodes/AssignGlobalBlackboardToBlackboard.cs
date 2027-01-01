using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGlobalBlackboardToBlackboard : ActionNode
    {
        public string _globalblackboardKey;
        public string _globalBbKeyFormBb;
        public string _blackboardKey;
        public BattleGlobalBlackboard.BlackboardChannel _channel;
        public bool _assignString;

        public override SourceType allowedSource
        {
            [Rva(0x10e47d0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e4830)] get { throw new NoImpl(0x10e4830); }
        }
        [Rva(0x10e4590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e4590); }
        [Rva(0x10e4760)] public AssignGlobalBlackboardToBlackboard() { throw new NoImpl(0x10e4760); }
    }
}
