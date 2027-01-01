using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAddBondStackCount : ActionNode
    {
        public ActionTargetType _target;
        public bool _useTargetBond;
        public List<string> _bondIds;
        public int _countDefault;
        public string _countKey;
        public bool _isTemp;

        public override SourceType allowedSource
        {
            [Rva(0x10c9e70)] get { return SourceType.ALL; }
        }
        [Rva(0x10c9890)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c9890); }
        [Rva(0x10c9e10)] public AutoChessAddBondStackCount() { throw new NoImpl(0x10c9e10); }
    }
}
