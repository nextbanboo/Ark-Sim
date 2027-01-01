using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBlackboardMainline12 : ActionNode
    {
        public string _abilityName;
        public ActionTargetType _sourceType;
        public string _blackboardKey;
        public bool _viaStandsCount;
        public string _rewriteBlackboardKey;
        public bool _viaHostBuffStackCount;
        public string _hostBuffID;

        public override SourceType allowedSource
        {
            [Rva(0x11c0090)] get { return SourceType.ALL; }
        }
        [Rva(0x11bfbe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bfbe0); }
        [Rva(0x11c0000)] public ModifyBlackboardMainline12() { throw new NoImpl(0x11c0000); }
    }
}
