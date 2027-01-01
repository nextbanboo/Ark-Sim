using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSurroundBuildingCountToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;
        public List<string> _filterTags;
        public bool _filterTagsRequireAll;

        public override SourceType allowedSource
        {
            [Rva(0x11c66c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c64a0)] public bool PassesFilterTags(Entity entity) { throw new NoImpl(0x11c64a0); }
        [Rva(0x11c60c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c60c0); }
        [Rva(0x11c65e0)] public AssignSurroundBuildingCountToBB() { throw new NoImpl(0x11c65e0); }
    }
}
