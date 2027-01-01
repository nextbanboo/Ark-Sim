using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearOverlappedCharacterIfExist : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x126dcb0)] get { return SourceType.ALL; }
        }
        [Rva(0x126da30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126da30); }
        [Rva(0x126dc50)] public ClearOverlappedCharacterIfExist() { throw new NoImpl(0x126dc50); }
    }
}
