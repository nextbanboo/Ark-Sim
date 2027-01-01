using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BlackboardAdd : ActionNode
    {
        public string _blackboardKey;
        public string _blackboardKeyFromBb;
        public int _addition;
        public string _additionKey;
        public bool _isFloat;
        public string _outputKey;
        public string _maxKey;

        public bool blackboardKeyEmpty
        {
            [Rva(0x10e9c50)] get { throw new NoImpl(0x10e9c50); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10e9bf0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e9cb0)] get { throw new NoImpl(0x10e9cb0); }
        }
        [Rva(0x10e9860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(blackboard==null)return false;var k=_blackboardKey;if(!string.IsNullOrEmpty(_blackboardKeyFromBb))k=blackboard.GetStringOrDefault(_blackboardKeyFromBb,k,true);if(string.IsNullOrEmpty(k))return false;float v;if(_isFloat){float a=blackboard.GetFloatOrDefault(k,0f,false);float b=string.IsNullOrEmpty(_additionKey)?_addition:blackboard.GetFloatOrDefault(_additionKey,_addition,false);v=a+b;if(!string.IsNullOrEmpty(_maxKey)){float max=blackboard.GetFloatOrDefault(_maxKey,v,false);if(max<=v)v=max;}}else{int a=blackboard.GetIntOrDefault(k,0,false);int b=string.IsNullOrEmpty(_additionKey)?_addition:blackboard.GetIntOrDefault(_additionKey,_addition,false);int sum=a+b;if(!string.IsNullOrEmpty(_maxKey))sum=Math.Min(sum,blackboard.GetIntOrDefault(_maxKey,sum,false));v=sum;}blackboard.Assign(string.IsNullOrEmpty(_outputKey)?k:_outputKey,v);return true; }
        [Rva(0x10e9ad0)] public string _GetBlackboardKeys(Blackboard blackboard, string blackboardKeyFromBb, string blackboardKey) { throw new NoImpl(0x10e9ad0); }
        [Rva(0x10e9b90)] public BlackboardAdd() { throw new NoImpl(0x10e9b90); }
    }
}
