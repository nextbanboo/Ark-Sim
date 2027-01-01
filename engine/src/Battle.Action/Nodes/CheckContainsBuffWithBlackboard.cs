using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsBuffWithBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public BlackboardSetting[] _blackboardSettings;

        public override SourceType allowedSource
        {
            [Rva(0x120acb0)] get { return SourceType.ALL; }
        }
        [Rva(0x120aab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120aab0); }
        [Rva(0x120ac40)] public CheckContainsBuffWithBlackboard() { throw new NoImpl(0x120ac40); }

        public partial class BlackboardSetting
        {
            public bool useValOrStrValAsDefaultVal;
            public string key;
            public float val;
            public string valStr;
            public bool onlyCheckKeyExists;

            [Rva(0x52acc0)] public BlackboardSetting() { }
        }
    }
}
