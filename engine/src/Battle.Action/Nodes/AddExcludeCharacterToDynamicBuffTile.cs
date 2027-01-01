using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddExcludeCharacterToDynamicBuffTile : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1253070)] get { return SourceType.ALL; }
        }
        [Rva(0x1252de0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_targetType) as Character;if(c==null || !c.alive)return false;var r=c.rootTile.gameObject.GetComponent<ResetTileWhenCharacterLeave>();if(r==null)return false;r.AddExcludeCharacter(c);return true; }
        [Rva(0x1253000)] public AddExcludeCharacterToDynamicBuffTile() { throw new NoImpl(0x1253000); }
    }
}
