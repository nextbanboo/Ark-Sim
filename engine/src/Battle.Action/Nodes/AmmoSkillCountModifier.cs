using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AmmoSkillCountModifier : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _modifyMaxCount;
        public bool _restoreMaxCount;
        public string _addCountBBKey;
        public int _addCount;
        public bool _addCountUsePercent;
        public bool _recoverEventCount;
        public string _recoverCountBBKey;
        public int _recoverCount;
        public bool _recoverCountUsePercent;
        public bool _recoverSkipLimitCheck;
        public bool _consumeEventCount;
        public string _consumeCountBBKey;
        public int _consumeCount;
        public bool _discardRemainingCount;
        public bool _discardSoft;
        public bool _triggerConsumeEvent;
        public bool _useEvtRetAsReturnValue;

        public bool addMaxCount
        {
            [Rva(0x11dc860)] get { throw new NoImpl(0x11dc860); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11dc8d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11dc390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dc390); }
        [Rva(0x11dc7f0)] public AmmoSkillCountModifier() { throw new NoImpl(0x11dc7f0); }
    }
}
