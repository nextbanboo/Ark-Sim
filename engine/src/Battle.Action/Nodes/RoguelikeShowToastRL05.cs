using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeShowToastRL05 : ActionNode
    {
        public Torappu.Battle.UI.UIRoguelikePluginRL05.ToastTypeRL05 _toastTypeRL05;
        public float _lastTime;

        public override SourceType allowedSource
        {
            [Rva(0x11cf6f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cf4f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cf4f0); }
        [Rva(0x11cf680)] public RoguelikeShowToastRL05() { throw new NoImpl(0x11cf680); }
    }
}
