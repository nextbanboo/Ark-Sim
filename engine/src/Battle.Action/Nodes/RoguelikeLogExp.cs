using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeLogExp : ActionNode
    {
        public ActionTargetType _target;
        public ExpType _expType;
        public string _expKey;

        public override SourceType allowedSource
        {
            [Rva(0x11cef50)] get { return SourceType.ALL; }
        }
        [Rva(0x11cecb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cecb0); }
        [Rva(0x11ceef0)] public RoguelikeLogExp() { throw new NoImpl(0x11ceef0); }

        public enum ExpType
        {
            ENEMY_KILLED = 0,
            TRAP_GAINED = 1,
        }
    }
}
