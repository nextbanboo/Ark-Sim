using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ShadvrProgressUpdate : ActionNode
    {
        public string _inputBbKey;
        public string _addendBbKey;
        public string _normalModeScaleKey;
        public string _halveScaleKey;
        public ActionTargetType _targetType;
        public int _halveModeIndex;
        public string _halveAdvanceBuffKey;
        public int _normalModeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x11adc90)] get { return SourceType.ALL; }
        }
        [Rva(0x11ad860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ad860); }
        [Rva(0x11adb70)] public ShadvrProgressUpdate() { throw new NoImpl(0x11adb70); }
    }
}
