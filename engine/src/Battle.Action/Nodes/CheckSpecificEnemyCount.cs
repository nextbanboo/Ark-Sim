using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSpecificEnemyCount : ActionNode
    {
        public ActionTargetType _targetType;
        public string _enemyId;
        public string _limitAmountKey;
        public int _limitAmount;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x1215440)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1215060)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1215060); }
        [Rva(0x12153d0)] public CheckSpecificEnemyCount() { throw new NoImpl(0x12153d0); }
    }
}
