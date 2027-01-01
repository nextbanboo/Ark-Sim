using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Kalts2S3RecordCardInfoToSharedBlackboard : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1260b80)] get { return SourceType.ALL; }
        }
        [Rva(0x1260950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;var r=c.skill.GetBehaviour<Kalts2StatesRecorder>();if(r==null)return false;r.RecordCardInfoToSharedBlackboard();return true; }
        [Rva(0x1260b10)] public Kalts2S3RecordCardInfoToSharedBlackboard() { throw new NoImpl(0x1260b10); }
    }
}
