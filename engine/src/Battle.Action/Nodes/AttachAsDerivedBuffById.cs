using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AttachAsDerivedBuffById : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _finishDerivedBuffIfParentFinish;
        public bool _attachToSourceHost;
        public bool _finishDerivedBuffIfNoParent;

        public override SourceType allowedSource
        {
            [Rva(0x1106430)] get { return SourceType.ALL; }
        }
        [Rva(0x1106130)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_sourceType) as Unit;if(u==null)return false;if(_loadFromBlackboard)_buffKey=blackboard.GetStringOrDefault("buff_key",_buffKey,true);Entity x=u;if(_attachToSourceHost){x=u.FetchHost();if(x==null)return false;}var b=x.buffContainer.GetFirstBuffByKey(_buffKey);if(_finishDerivedBuffIfNoParent&&b==null)snapshot.buff.MarkFinish(true);else Buff.AddDerivedBuffSafe(b,snapshot.buff,_finishDerivedBuffIfParentFinish);return true; }
        [Rva(0x11063c0)] public AttachAsDerivedBuffById() { throw new NoImpl(0x11063c0); }
    }
}
