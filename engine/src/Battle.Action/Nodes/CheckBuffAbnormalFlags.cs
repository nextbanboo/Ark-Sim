using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuffAbnormalFlags : ActionNode
    {
        public BuffType _buffType;
        public List<AbnormalFlag> _abnormalFlags;
        public List<AbnormalCombo> _abnormalCombos;
        public bool _allMustMatch;

        public override SourceType allowedSource
        {
            [Rva(0x11f5ce0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f56b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f56b0); }
        [Rva(0x11f5c80)] public CheckBuffAbnormalFlags() { throw new NoImpl(0x11f5c80); }

        public enum BuffType
        {
            NONE = 0,
            BUFF = 1,
            MAIN_BUFF = 2,
        }
    }
}
