using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BattleEventCenterEmitPluginEvt : ActionNode
    {
        public int _eventId;
        public string _strVal;
        public int _intVal;
        public float _floatVal;
        public bool _floatValFromBlackboard;
        public string _floatValBlackboardKey;
        public bool _emitWithTarget;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11dd310)] get { return SourceType.ALL; }
        }
        [Rva(0x11dd0d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dd0d0); }
        [Rva(0x11dd2a0)] public BattleEventCenterEmitPluginEvt() { throw new NoImpl(0x11dd2a0); }
    }
}
