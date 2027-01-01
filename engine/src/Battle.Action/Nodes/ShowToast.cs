using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShowToast : ActionNode
    {
        public Torappu.Battle.UI.UIToastController.ToastType _toastType;
        public Torappu.Battle.UI.UIToastController.SeType _seType;
        public float _lastTime;
        public bool _descriptionUseStringTableKey;
        public ActionTargetType _target;
        public int _priority;
        public string _toastKey;
        public bool _useTargetId;
        public bool _useTargetName;
        public bool _useTargetDescription;

        public override SourceType allowedSource
        {
            [Rva(0x12ad020)] get { return SourceType.ALL; }
        }
        [Rva(0x12acc80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12acc80); }
        [Rva(0x12acf80)] public ShowToast() { throw new NoImpl(0x12acf80); }
    }
}
