using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3CancelExtraBuildableChecker : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x12608f0)] get { return SourceType.ALL; }
        }
        [Rva(0x12606c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;var r=c.skill.GetBehaviour<Kalts2StatesRecorder>();if(r==null)return false;r.Kalts2S3ClearExtraBuildableChecker();return true; }
        [Rva(0x1260880)] public Kalts2S3CancelExtraBuildableChecker() { throw new NoImpl(0x1260880); }
    }
}
