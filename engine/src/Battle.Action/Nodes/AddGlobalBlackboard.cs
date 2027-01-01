using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddGlobalBlackboard : ActionNode
    {
        public string _blackboardKey;
        public string _bbKeyFormBb;
        public BattleGlobalBlackboard.BlackboardChannel _channel;
        public float _value;
        public string _valueBlackboardKey;
        public bool _addString;
        public string _valueStr;
        public bool _overwrite;

        public override SourceType allowedSource
        {
            [Rva(0x1151bf0)] get { return SourceType.ALL; }
        }
        [Rva(0x1151970)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1151970); }
        [Rva(0x1151b60)] public AddGlobalBlackboard() { throw new NoImpl(0x1151b60); }
    }
}
