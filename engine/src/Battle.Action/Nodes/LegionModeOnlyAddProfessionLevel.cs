using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAddProfessionLevel : ActionNode
    {
        public ActionTargetType _targetType;
        public int _levelCnt;
        public bool _specifyProfessionCategory;
        public ProfessionCategory _professionCategory;
        public bool _addSourceProfessionLevel;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a2020)] get { return SourceType.ALL; }
        }
        [Rva(0x11a1cc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a1cc0); }
        [Rva(0x11a1fb0)] public LegionModeOnlyAddProfessionLevel() { throw new NoImpl(0x11a1fb0); }
    }
}
