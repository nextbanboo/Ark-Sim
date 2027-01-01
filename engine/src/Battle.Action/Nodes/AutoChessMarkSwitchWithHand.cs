using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessMarkSwitchWithHand : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _target;
        public Torappu.Battle.AutoChess.AutoChessBattleEntityManager.SwitchSelectType _selectType;
        public Torappu.Battle.AutoChess.AutoChessBattleEntityManager.SwitchPutType _putType;
        public bool _checkBond;
        public string _bondId;
        public string _bondIdBBKey;
        public bool _checkBuildable;
        public BuildableType _buildableType;
        public string _buildableBBKey;
        public bool _checkOriginBuildable;
        public bool _checkProfession;
        public ProfessionCategory _professionMask;
        public string _professionBBKey;
        public bool _createBuffToTarget;
        public BuffData _buff;

        public override SourceType allowedSource
        {
            [Rva(0x10d3890)] get { return SourceType.ALL; }
        }
        [Rva(0x10d3710)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10d3710); }
        [Rva(0x10d3100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d3100); }
        [Rva(0x10d37b0)] public AutoChessMarkSwitchWithHand() { throw new NoImpl(0x10d37b0); }
    }
}
