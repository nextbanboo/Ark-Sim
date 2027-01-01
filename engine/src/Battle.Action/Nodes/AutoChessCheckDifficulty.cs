using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCheckDifficulty : ActionNode
    {
        public ActAutoChessModeDifficultyType _difficultyMode;

        public override SourceType allowedSource
        {
            [Rva(0x10cd6b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cd550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cd550); }
        [Rva(0x10cd650)] public AutoChessCheckDifficulty() { throw new NoImpl(0x10cd650); }
    }
}
