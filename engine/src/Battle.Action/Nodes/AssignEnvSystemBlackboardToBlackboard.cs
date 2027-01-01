using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnvSystemBlackboardToBlackboard : ActionNode
    {
        public string _envKey;
        public string _envBlackboardKey;
        public string _outputKey;
        public bool _tryRuntimeLoad;
        public bool _useBlackboardForRuntimeLoad;

        public override SourceType allowedSource
        {
            [Rva(0x116cff0)] get { return SourceType.ALL; }
        }
        [Rva(0x116cac0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116cac0); }
        [Rva(0x116cce0)] public static bool TryGetEnvSystemBlackboardData(GlobalEnvSystem envSystem, string blackboardKey, out Blackboard.DataPair data) { throw new NoImpl(0x116cce0); }
        [Rva(0x116ceb0)] public static bool TryGetEnvSystemBlackboard(GlobalEnvSystem envSystem, out Blackboard blackboard) { throw new NoImpl(0x116ceb0); }
        [Rva(0x116c9c0)] public static void AssignBlackboardData(Blackboard blackboard, string outputKey, Blackboard.DataPair data) { throw new NoImpl(0x116c9c0); }
        [Rva(0x116cf90)] public AssignEnvSystemBlackboardToBlackboard() { throw new NoImpl(0x116cf90); }
    }
}
