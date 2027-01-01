using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyGetGoldViaProfessionBuffCount : ActionNode
    {
        public ActionTargetType _targetType;
        public int _goldPerBuff;
        public bool _loadFromBlackboard;
        public string _goldPerBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x11a81a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a7ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a7ed0); }
        [Rva(0x11a8100)] public LegionModeOnlyGetGoldViaProfessionBuffCount() { throw new NoImpl(0x11a8100); }
    }
}
