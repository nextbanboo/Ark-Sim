using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyModifyDangerUpgradeTimeScale : ActionNode
    {
        public float _value;
        public bool _useBb;
        public string _key;
        public const string LEGION_MODE_DEFALUT_GLOBAL_BUFF = "legion_mode_enemy_boost";

        public override SourceType allowedSource
        {
            [Rva(0x11a9f00)] get { return SourceType.ALL; }
        }
        public Torappu.Battle.GameMode.GameModeFactory.LegionGameMode legionMode
        {
            [Rva(0x11a9f60)] get { throw new NoImpl(0x11a9f60); }
        }
        [Rva(0x11a9b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a9b60); }
        [Rva(0x11a9e70)] public LegionModeOnlyModifyDangerUpgradeTimeScale() { throw new NoImpl(0x11a9e70); }
    }
}
