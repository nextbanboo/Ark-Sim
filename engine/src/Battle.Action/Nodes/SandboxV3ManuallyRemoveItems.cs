using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ManuallyRemoveItems : ActionNode
    {
        public ActionTargetType _target;
        public bool _singleItem;
        public string _itemIdsBbKey;
        public string _itemCntBbKey;
        public bool _allowEmpty;
        public Torappu.Battle.SandboxV3.ItemChangeReason _reason;

        public override SourceType allowedSource
        {
            [Rva(0x11d9460)] get { return SourceType.ALL; }
        }
        [Rva(0x11d8c30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d8c30); }
        [Rva(0x11d92c0)] public bool _RemoveSingleItem(Blackboard blackboard, Torappu.Battle.GameMode.GameModeFactory.SandboxV3GameMode gameMode, Unit unit) { throw new NoImpl(0x11d92c0); }
        [Rva(0x11d8ea0)] public bool _RemoveMultiItems(Blackboard blackboard, Torappu.Battle.GameMode.GameModeFactory.SandboxV3GameMode gameMode, Unit unit) { throw new NoImpl(0x11d8ea0); }
        [Rva(0x11d9400)] public SandboxV3ManuallyRemoveItems() { throw new NoImpl(0x11d9400); }
    }
}
