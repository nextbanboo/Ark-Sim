using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyOverlapSourceIdWithAllCardId : ActionNode
    {
        public ActionTargetType _target;
        public bool _verifyPlayerSide;
        public bool _exceptSelf;
        public bool _exceptTokenAndTrap;
        public bool _isRemove;
        public bool _useUid;

        public override SourceType allowedSource
        {
            [Rva(0x12770d0)] get { return SourceType.ALL; }
        }
        [Rva(0x12769f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12769f0); }
        [Rva(0x1276ec0)] public void ProcessSourceCard(Character owner, Deck.Card card) { throw new NoImpl(0x1276ec0); }
        [Rva(0x1277070)] public ModifyOverlapSourceIdWithAllCardId() { throw new NoImpl(0x1277070); }
    }
}
