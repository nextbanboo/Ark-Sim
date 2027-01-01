using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyEnvSystemBlackboard : ActionNode
    {
        public string _envKey;
        public string _envBlackboardKey;
        public string _fromBlackboardKey;
        public bool _isStringValue;
        public float _value;
        public string _valueStr;
        public bool _addBasedOriginValue;
        public bool _checkFromBlackboardValue;
        public bool _tryRuntimeLoad;
        public bool _useBlackboardForRuntimeLoad;

        public override SourceType allowedSource
        {
            [Rva(0x1179990)] get { return SourceType.ALL; }
        }
        [Rva(0x1179530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1179530); }
        [Rva(0x1179900)] public ModifyEnvSystemBlackboard() { throw new NoImpl(0x1179900); }
    }
}
