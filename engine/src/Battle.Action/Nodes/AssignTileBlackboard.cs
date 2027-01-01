using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTileBlackboard : ActionNode
    {
        public bool _useTargetRootTile;
        public bool _useTargetOldTile;
        public bool _useProjectileTile;
        public ActionTargetType _targetType;
        public bool _getTileFromBlackboard;
        public string _tileKey;
        public bool _isRemove;
        public float _defaultValue;
        public string _valueKey;
        public bool _isString;
        public string _assignKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f2900)] get { return SourceType.ALL; }
        }
        [Rva(0x11f2450)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f2450); }
        [Rva(0x11f2870)] public AssignTileBlackboard() { throw new NoImpl(0x11f2870); }
    }
}
