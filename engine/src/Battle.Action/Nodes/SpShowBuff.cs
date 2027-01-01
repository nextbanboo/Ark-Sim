using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpShowBuff : ActionNode
    {
        public ActionTargetType _targetType;
        public string _spShowBuffKey;
        public bool _isSelf;
        public bool _isSkillCountDown;
        public AdvancedSpShowBuffType _advancedShowType;

        public override SourceType allowedSource
        {
            [Rva(0x1103570)] get { return SourceType.ALL; }
        }
        [Rva(0x1103310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1103310); }
        [Rva(0x1103510)] public SpShowBuff() { throw new NoImpl(0x1103510); }
    }
}
