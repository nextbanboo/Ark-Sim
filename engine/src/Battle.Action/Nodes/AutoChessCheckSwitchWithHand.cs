using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCheckSwitchWithHand : ActionNode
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

        public override SourceType allowedSource
        {
            [Rva(0x10cf0c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ce660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ce660); }
        [Rva(0x10cecb0)] public bool _CheckSwitchWithHand(Torappu.Battle.AutoChess.ChessInst sourceChessInst, Torappu.Battle.AutoChess.AutoChessBattleEntityManager.SwitchOption switchOption) { throw new NoImpl(0x10cecb0); }
        [Rva(0x10cef40)] public bool _VerifyHand(Torappu.Battle.AutoChess.ChessInst targetChessInst) { throw new NoImpl(0x10cef40); }
        [Rva(0x10cf030)] public AutoChessCheckSwitchWithHand() { throw new NoImpl(0x10cf030); }
    }
}
