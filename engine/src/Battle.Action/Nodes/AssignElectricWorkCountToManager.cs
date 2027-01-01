using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignElectricWorkCountToManager : ActionNode
    {
        public ActionTargetType _target;
        public BuildingElectricManager.WorkType _workType;
        public int count;

        public override SourceType allowedSource
        {
            [Rva(0x11dcdc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11dcbe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dcbe0); }
        [Rva(0x11dcd60)] public AssignElectricWorkCountToManager() { throw new NoImpl(0x11dcd60); }
    }
}
