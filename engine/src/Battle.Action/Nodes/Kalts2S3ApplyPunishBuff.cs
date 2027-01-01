using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3ApplyPunishBuff : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1260660)] get { return SourceType.ALL; }
        }
        [Rva(0x1260430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1260430); }
        [Rva(0x12605f0)] public Kalts2S3ApplyPunishBuff() { throw new NoImpl(0x12605f0); }
    }
}
