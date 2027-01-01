using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeShowToastRL04 : ActionNode
    {
        public Torappu.Battle.UI.UIRoguelikePluginRL04.ToastTypeRL04 _toastTypeRL04;
        public float _lastTime;

        public override SourceType allowedSource
        {
            [Rva(0x11cf490)] get { return SourceType.ALL; }
        }
        [Rva(0x11cf290)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cf290); }
        [Rva(0x11cf420)] public RoguelikeShowToastRL04() { throw new NoImpl(0x11cf420); }
    }
}
