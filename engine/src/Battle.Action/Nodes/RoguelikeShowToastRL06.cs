using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeShowToastRL06 : ActionNode
    {
        public Torappu.Battle.UI.UIRoguelikePluginRL06.ToastTypeRL06 _toastTypeRL06;
        public float _lastTime;

        public override SourceType allowedSource
        {
            [Rva(0x11cf950)] get { return SourceType.ALL; }
        }
        [Rva(0x11cf750)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cf750); }
        [Rva(0x11cf8e0)] public RoguelikeShowToastRL06() { throw new NoImpl(0x11cf8e0); }
    }
}
