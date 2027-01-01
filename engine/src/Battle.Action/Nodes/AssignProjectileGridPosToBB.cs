using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignProjectileGridPosToBB : ActionNode
    {
        public string _rowKey;
        public string _colKey;
        public bool _useSourceManagedProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x10e70c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e6de0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var p=snapshot.projectile;if(_useSourceManagedProjectile && snapshot.source!=null){var list=snapshot.source.managedProjectiles;if(!CollectionExtensions.IsNullOrEmpty(list))p=list[0].Lock();}if(p==null)return false;var g=p.gridPosition;blackboard.Assign(_rowKey,(float)g.row);blackboard.Assign(_colKey,(float)g.col);return true; }
        [Rva(0x10e7010)] public AssignProjectileGridPosToBB() { throw new NoImpl(0x10e7010); }
    }
}
