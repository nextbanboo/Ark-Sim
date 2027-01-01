using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterCntByProfession : ActionNode
    {
        public ProfessionCategory[] _profession;
        public int _compareCnt;
        public CompareType _condType;
        public string _blackboardKey;
        public bool _assignToBB;
        public string _assignBlackboardKey;

        public ProfessionCategory professionGroup
        {
            [Rva(0x1216e90)] get { throw new NoImpl(0x1216e90); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1216e30)] get { return SourceType.ALL; }
        }
        [Rva(0x1216a20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1216a20); }
        [Rva(0x1216d80)] public FilterCharacterCntByProfession() { throw new NoImpl(0x1216d80); }
    }
}
