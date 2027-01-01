using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterData : ActionNode
    {
        public ActionTargetType _target;
        public bool _filterPredefine;
        public bool _filterAlias;
        public bool _filterAliasFixed;

        public override SourceType allowedSource
        {
            [Rva(0x1209eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1209c50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null||_filterPredefine&&!c.isBuiltPredefined)return false;var alias=string.Empty;if(_filterAlias&&!blackboard.TryGetString("alias",out alias))return false;return _filterAliasFixed||string.Equals(alias,c.data.alias,StringComparison.Ordinal); }
        [Rva(0x1209e50)] public CheckCharacterData() { throw new NoImpl(0x1209e50); }
    }
}
