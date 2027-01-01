using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignProfessionCntToBlackboard : ActionNode
    {
        public ProfessionCategory _professionCategory;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e6a00)] get { return SourceType.ALL; }
        }
        [Rva(0x10e66c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e66c0); }
        [Rva(0x10e69a0)] public AssignProfessionCntToBlackboard() { throw new NoImpl(0x10e69a0); }
    }
}
