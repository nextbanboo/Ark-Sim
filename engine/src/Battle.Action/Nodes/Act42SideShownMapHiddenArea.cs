using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act42SideShownMapHiddenArea : ActionNode
    {
        public string _envSysKey;
        public string _areaPreStrKey;
        public string _areaIndexKey;

        public override SourceType allowedSource
        {
            [Rva(0x12691f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1268f90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1268f90); }
        [Rva(0x1269160)] public Act42SideShownMapHiddenArea() { throw new NoImpl(0x1269160); }
    }
}
