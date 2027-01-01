using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddBuffToRandomCharacterWithSpecificBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public string _buffKey;
        public bool _excludeToken;
        public bool _excludeTrap;
        public bool _excludeSpecificTarget;
        public ActionTargetType _excludeTargetType;
        public BuffData _buff;
        public bool _isDerivedBuff;
        public bool _finishDerivedBuffIfParentFinish;

        public override SourceType allowedSource
        {
            [Rva(0x11c5580)] get { return SourceType.ALL; }
        }
        [Rva(0x11c4e00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c4e00); }
        [Rva(0x11c5450)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11c5450); }
        [Rva(0x11c54e0)] public AddBuffToRandomCharacterWithSpecificBuff() { throw new NoImpl(0x11c54e0); }
    }
}
