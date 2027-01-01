using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBlackboard : ActionNode
    {
        public string _blackboardKeys;
        public string _fromBlackboardKeys;
        public float _value;
        public bool _addBasedOriginValue;
        public bool _checkFromBlackboardValue;

        public bool fromBlackboardKeysValid
        {
            [Rva(0x1262800)] get { throw new NoImpl(0x1262800); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x12627a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1262580)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_blackboardKeys)||_checkFromBlackboardValue&&!blackboard.ContainsKey(_fromBlackboardKeys))return false;if(!string.IsNullOrEmpty(_fromBlackboardKeys) && blackboard.TryGetFP(_fromBlackboardKeys,out var f)){if(_addBasedOriginValue)f=f+(FP)blackboard.GetFloatOrDefault(_blackboardKeys,0f,false);blackboard.Assign(_blackboardKeys,f);}else blackboard.Assign(_blackboardKeys,_value);return true; }
        [Rva(0x1262740)] public ModifyBlackboard() { throw new NoImpl(0x1262740); }
    }
}
