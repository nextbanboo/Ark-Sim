using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignPlayTimeToBB : ActionNode
    {
        public string _blackboardKey;
        public Clock _clock;

        public override SourceType allowedSource
        {
            [Rva(0x10e6420)] get { return SourceType.ALL; }
        }
        [Rva(0x10e6230)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e6230); }
        [Rva(0x10e63c0)] public AssignPlayTimeToBB() { throw new NoImpl(0x10e63c0); }

        public enum Clock
        {
            FIXED_PLAY_TIME = 0,
            USER_FIXED_PLAY_TIME = 1,
            FIXED_FRAME_COUNT = 2,
        }
    }
}
