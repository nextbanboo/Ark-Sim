using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffMarkInAbilityBlackboard : BaseCreateCardBuff
    {
        public ActionTargetType _sourceType;
        public string _abilityName;
        public InfoType _infoType;

        public override SourceType allowedSource
        {
            [Rva(0x110d8b0)] get { return SourceType.ALL; }
        }
        [Rva(0x110d3e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110d3e0); }
        [Rva(0x110d7e0)] public CreateCardBuffMarkInAbilityBlackboard() { throw new NoImpl(0x110d7e0); }

        public enum InfoType
        {
            ID = 0,
            UNIQUE_ID = 1,
        }
    }
}
