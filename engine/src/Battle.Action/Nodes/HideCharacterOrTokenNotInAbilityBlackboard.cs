using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideCharacterOrTokenNotInAbilityBlackboard : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _abilityName;
        public InfoType _infoType;

        public override SourceType allowedSource
        {
            [Rva(0x12881c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1287ac0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1287ac0); }
        [Rva(0x1288130)] public HideCharacterOrTokenNotInAbilityBlackboard() { throw new NoImpl(0x1288130); }

        public enum InfoType
        {
            ID = 0,
            UNIQUE_ID = 1,
        }
    }
}
