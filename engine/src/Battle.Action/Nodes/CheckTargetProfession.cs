using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetProfession : ActionNode
    {
        public ActionTargetType _targetType;
        public ProfessionCategory[] _profession;
        public bool _readProfessionFromBlackboard;
        public bool _checkSubProfession;
        public string _subProfessions;

        public ProfessionCategory professionGroup
        {
            [Rva(0x1215890)] get { throw new NoImpl(0x1215890); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1215830)] get { return SourceType.ALL; }
        }
        [Rva(0x12154a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12154a0); }
        [Rva(0x12157d0)] public CheckTargetProfession() { throw new NoImpl(0x12157d0); }
    }
}
