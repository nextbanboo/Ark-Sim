using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignBondCharCntToBB : ActionNode
    {
        public ActionTargetType _target;
        public bool _getPlayerIndexFormBB;
        public string _playerIndexBBKey;
        public string _bondId;
        public string _keyToStoreCnt;
        public bool _filterCount;
        public string _keyToCompare;
        public CompareType _condType;
        public bool _useMaxBondCharCntInCurArea;
        public List<int> m_areaPlayerIndexes;

        public override SourceType allowedSource
        {
            [Rva(0x10caa30)] get { return SourceType.ALL; }
        }
        [Rva(0x10ca460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ca460); }
        [Rva(0x10ca740)] public int _GetMaxBondCharCntInCurArea(int playerIndex, int count) { throw new NoImpl(0x10ca740); }
        [Rva(0x10ca950)] public AutoChessAssignBondCharCntToBB() { throw new NoImpl(0x10ca950); }
    }
}
