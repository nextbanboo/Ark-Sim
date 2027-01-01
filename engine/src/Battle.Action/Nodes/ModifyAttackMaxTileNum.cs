using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAttackMaxTileNum : ActionNode
    {
        public ActionTargetType _targetType;
        public int _maxTileNum;
        public int _modeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x1262330)] get { return SourceType.ALL; }
        }
        [Rva(0x12620e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12620e0); }
        [Rva(0x12622c0)] public ModifyAttackMaxTileNum() { throw new NoImpl(0x12622c0); }
    }
}
