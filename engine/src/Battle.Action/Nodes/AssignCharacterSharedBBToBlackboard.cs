using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCharacterSharedBBToBlackboard : ActionNode
    {
        public ActionTargetType _character;
        public string _sourceBBKey;
        public string _sourceKeyFromBBKey;
        public string _targetBBKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e0ed0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10e0f30)] get { throw new NoImpl(0x10e0f30); }
        }
        [Rva(0x10e0c70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_character) as Character;if(c==null||string.IsNullOrEmpty(_targetBBKey))return false;var k=_sourceBBKey;if(!string.IsNullOrEmpty(_sourceKeyFromBBKey))k=blackboard.GetStringOrDefault(_sourceKeyFromBBKey,k,false);if(string.IsNullOrEmpty(k)||!c.sharedData.blackboard.TryGetFloat(k,out var v))return false;blackboard.Assign(_targetBBKey,v);return true; }
        [Rva(0x10e0e70)] public AssignCharacterSharedBBToBlackboard() { throw new NoImpl(0x10e0e70); }
    }
}
