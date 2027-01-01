using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyLrtsiaCheckDamageBlocked : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public string _abilityName;
        public float _blockAngle;
        public string _angleKey;
        public bool _clockWise;

        public override SourceType allowedSource
        {
            [Rva(0x125d200)] get { return SourceType.ALL; }
        }
        [Rva(0x125cbe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125cbe0); }
        [Rva(0x125d160)] public EnemyLrtsiaCheckDamageBlocked() { throw new NoImpl(0x125d160); }
    }
}
