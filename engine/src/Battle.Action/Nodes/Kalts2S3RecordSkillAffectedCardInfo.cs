using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3RecordSkillAffectedCardInfo : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1289280)] get { return SourceType.ALL; }
        }
        [Rva(0x1288fb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1288fb0); }
        [Rva(0x1289210)] public Kalts2S3RecordSkillAffectedCardInfo() { throw new NoImpl(0x1289210); }
    }
}
