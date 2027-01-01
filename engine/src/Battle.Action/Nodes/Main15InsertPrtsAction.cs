using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main15InsertPrtsAction : ActionNode, IBuffSource
    {
        public Mainline15PrtsManager.PrtsActionType _actionType;
        public int _priority;
        public ActionTargetType _sourceType;
        public BuffData _buffData;
        public bool _chooseMostCharSurroud;
        public bool _chooseMostEnemySurroud;
        public bool _chooseSource;
        public string _enemyKeyFly;
        public string _enemyKeyHL;
        public string _enemyKeyLL;

        public override SourceType allowedSource
        {
            [Rva(0x11be970)] get { return SourceType.ALL; }
        }
        public bool needSource
        {
            [Rva(0x11bebe0)] get { throw new NoImpl(0x11bebe0); }
        }
        public bool needCreateBuff
        {
            [Rva(0x11beaf0)] get { throw new NoImpl(0x11beaf0); }
        }
        public bool isMoveDragSource
        {
            [Rva(0x11bea30)] get { return _actionType == Mainline15PrtsManager.PrtsActionType.MOVE_AND_DRAG_SOURCE; }
        }
        public bool isMoveCreateBuff
        {
            [Rva(0x11be9d0)] get { return _actionType == Mainline15PrtsManager.PrtsActionType.MOVE_AND_CREATEBUFF; }
        }
        public bool isMoveSpawnEnemy
        {
            [Rva(0x11bea90)] get { return _actionType == Mainline15PrtsManager.PrtsActionType.MOVE_AND_SPAWNENEMY; }
        }
        [Rva(0x11be340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11be340); }
        [Rva(0x11be790)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11be790); }
        [Rva(0x11be900)] public Main15InsertPrtsAction() { throw new NoImpl(0x11be900); }
    }
}
