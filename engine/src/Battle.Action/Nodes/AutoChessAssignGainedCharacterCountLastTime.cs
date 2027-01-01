using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignGainedCharacterCountLastTime : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10cc8a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cc590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cc590); }
        [Rva(0x10cc840)] public AutoChessAssignGainedCharacterCountLastTime() { throw new NoImpl(0x10cc840); }
    }
}
