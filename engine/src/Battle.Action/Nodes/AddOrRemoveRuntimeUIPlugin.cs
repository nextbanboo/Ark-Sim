using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddOrRemoveRuntimeUIPlugin : ActionNode
    {
        public bool _isRemove;
        public string _name;
        public string _playAudio;
        public Torappu.Battle.UI.UIController.RtUIPluginPosition _position;

        public override SourceType allowedSource
        {
            [Rva(0x1299c50)] get { return SourceType.ALL; }
        }
        [Rva(0x1299a60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1299a60); }
        [Rva(0x1299bf0)] public AddOrRemoveRuntimeUIPlugin() { throw new NoImpl(0x1299bf0); }
    }
}
