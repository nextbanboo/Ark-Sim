using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignBondStackCntToBB : ActionNode
    {
        public ActionTargetType _target;
        public bool _getPlayerIndexFormBB;
        public string _playerIndexBBKey;
        public string _bondBlackboardKey;
        public string _bondId;
        public string _keyToStoreCnt;
        public bool _checkDiffWithOldStoreCnt;
        public bool _byPosition;
        public bool _assignCurrentMaxBond;
        public bool _assignAllPlayerIndex;
        public bool _useMaxBondStackCntInCurArea;
        public List<int> m_areaPlayerIndexes;

        public override SourceType allowedSource
        {
            [Rva(0x10cbe00)] get { return SourceType.ALL; }
        }
        [Rva(0x10cada0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cada0); }
        [Rva(0x10cbc10)] public int _GetBondStackCnt(Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData playerData, string[] bondIds, bool checkBondActive) { throw new NoImpl(0x10cbc10); }
        [Rva(0x10cb9b0)] public bool TryGetPlayerData(Blackboard blackboard, Context.Snapshot snapshot, out Torappu.Battle.AutoChess.AutoChessPlayerDataModel.ScenePlayerData playerData) { throw new NoImpl(0x10cb9b0); }
        [Rva(0x10cbd20)] public AutoChessAssignBondStackCntToBB() { throw new NoImpl(0x10cbd20); }
    }
}
