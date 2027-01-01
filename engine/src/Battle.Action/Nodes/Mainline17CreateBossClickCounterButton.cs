using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Mainline17CreateBossClickCounterButton : ActionNode
    {
        public ActionTargetType _bossType;
        public Entity.MountPointType _mountPointType;
        public int _requiredClickCount;
        public float _duration;
        public bool _playEffect;
        public string _successBuffKey;
        public string _failedBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x1274240)] get { return SourceType.ALL; }
        }
        [Rva(0x1273f20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1273f20); }
        [Rva(0x1274180)] public Mainline17CreateBossClickCounterButton() { throw new NoImpl(0x1274180); }
    }
}
