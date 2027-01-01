using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main15FilterPrtsLastSubAction : ActionNode
    {
        public Mainline15PrtsManager.PrtsSubActionType _actionType;
        public bool _filterActionInstead;
        public Mainline15PrtsManager.PrtsActionType _mainActionType;

        public bool filterSubAction
        {
            [Rva(0x11be080)] get { return _filterActionInstead == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11be020)] get { return SourceType.ALL; }
        }
        [Rva(0x11bde00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bde00); }
        [Rva(0x11bdfc0)] public Main15FilterPrtsLastSubAction() { throw new NoImpl(0x11bdfc0); }
    }
}
