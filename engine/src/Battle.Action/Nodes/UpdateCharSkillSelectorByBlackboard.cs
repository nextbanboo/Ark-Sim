using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateCharSkillSelectorByBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public bool _useNumberValue;
        public int _defaultNum;
        public string _defaultStr;

        public override SourceType allowedSource
        {
            [Rva(0x10ef570)] get { return SourceType.ALL; }
        }
        [Rva(0x10ef2b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ef2b0); }
        [Rva(0x10ef4e0)] public UpdateCharSkillSelectorByBlackboard() { throw new NoImpl(0x10ef4e0); }
    }
}
