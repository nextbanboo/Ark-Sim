using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishCardBuffByKeyInAbilityBlackboard : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _abilityName;
        public InfoType _infoType;
        public string _cardBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x11135a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1113140)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1113140); }
        [Rva(0x1113510)] public FinishCardBuffByKeyInAbilityBlackboard() { throw new NoImpl(0x1113510); }

        public enum InfoType
        {
            ID = 0,
            UNIQUE_ID = 1,
        }
    }
}
