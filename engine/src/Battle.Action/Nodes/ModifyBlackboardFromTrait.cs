using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBlackboardFromTrait : ActionNode
    {
        public string _blackboardKeys;
        public string _fromBlackboardKeys;
        public float _value;
        public bool _addBasedOriginValue;
        public bool _checkFromBlackboardValue;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1289b50)] get { return SourceType.ALL; }
        }
        [Rva(0x1289820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1289820); }
        [Rva(0x1289ae0)] public ModifyBlackboardFromTrait() { throw new NoImpl(0x1289ae0); }
    }
}
