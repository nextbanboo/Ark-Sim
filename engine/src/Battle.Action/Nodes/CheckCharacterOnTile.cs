using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterOnTile : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkProfessionCategories;

        public override SourceType allowedSource
        {
            [Rva(0x125a290)] get { return SourceType.ALL; }
        }
        [Rva(0x125a090)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125a090); }
        [Rva(0x125a230)] public CheckCharacterOnTile() { throw new NoImpl(0x125a230); }
    }
}
