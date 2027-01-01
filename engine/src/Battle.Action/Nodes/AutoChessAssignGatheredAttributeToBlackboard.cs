using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignGatheredAttributeToBlackboard : ActionNode
    {
        public ActionTargetType _actionTargetType;
        public string _blackboardKey;
        public string[] _filterByBondIds;
        public AttributeType _attributeType;
        public string _scaleKey;
        public float _scale;

        public override SourceType allowedSource
        {
            [Rva(0x10ccdb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cc900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cc900); }
        [Rva(0x10ccd50)] public AutoChessAssignGatheredAttributeToBlackboard() { throw new NoImpl(0x10ccd50); }
    }
}
