using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideOnFireSeedEnterArea : ActionNode
    {
        public ActionTargetType _targetType;
        public string _areaIndexKey;
        public string _spGainKey;
        public int _defaultSpGain;

        public override SourceType allowedSource
        {
            [Rva(0x10c1260)] get { return SourceType.ALL; }
        }
        [Rva(0x10c0f30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c0f30); }
        [Rva(0x10c11a0)] public Act52SideOnFireSeedEnterArea() { throw new NoImpl(0x10c11a0); }
    }
}
