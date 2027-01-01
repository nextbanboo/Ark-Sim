using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UnitSummonApopsisEnemy : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public string _enemyKey;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public bool _addBuffToEnemy;
        public BuffData _buffToEnemy;

        public override SourceType allowedSource
        {
            [Rva(0x11dbe40)] get { return SourceType.ALL; }
        }
        public bool addBuffToEnemy
        {
            [Rva(0x11dbde0)] get { return _addBuffToEnemy; }
        }
        [Rva(0x11dbcd0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11dbcd0); }
        [Rva(0x11db650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11db650); }
        [Rva(0x11dbd80)] public UnitSummonApopsisEnemy() { throw new NoImpl(0x11dbd80); }
    }
}
