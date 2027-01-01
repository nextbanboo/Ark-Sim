using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignProjectileGridPosToAbilityBB : ActionNode
    {
        public string _abilityName;
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e6d80)] get { return SourceType.ALL; }
        }
        [Rva(0x10e6a60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var p=snapshot.projectile;if(p==null || p.source==null || !p.source.alive)return false;var g=p.gridPosition;if(!p.source.TryFindFirstAttachedAbility(_abilityName,out var a,false) || a==null)return false;a.blackboard.Assign(_rowKey,(float)g.row);a.blackboard.Assign(_colKey,(float)g.col);return true; }
        [Rva(0x10e6ca0)] public AssignProjectileGridPosToAbilityBB() { throw new NoImpl(0x10e6ca0); }
    }
}
