using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleFindNearestCharacterMapPos : ActionNode
    {
        public static int INVALID_DISTANCE;
        public ActionTargetType _sourcePosType;
        public MotionMode _motionMode;
        public string _colKey;
        public string _rowKey;

        public override SourceType allowedSource
        {
            [Rva(0x118bef0)] get { return SourceType.ALL; }
        }
        [Rva(0x118b8b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118b8b0); }
        [Rva(0x118be20)] public HalfIdleFindNearestCharacterMapPos() { throw new NoImpl(0x118be20); }
        static HalfIdleFindNearestCharacterMapPos() { } // .cctor 0x118bde0: static data is imported from original memory
    }
}
