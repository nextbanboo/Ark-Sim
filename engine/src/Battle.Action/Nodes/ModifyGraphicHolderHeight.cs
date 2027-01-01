using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyGraphicHolderHeight : ActionNode
    {
        public ActionTargetType _target;
        public float _offset;
        public string _OffsetKey;
        public float _duration;
        public string _durationKey;
        public string _audioSignalOnStop;
        public bool _useGlobalPos;

        public override SourceType allowedSource
        {
            [Rva(0x1276760)] get { return SourceType.ALL; }
        }
        [Rva(0x12764a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);if(x==null||!BattleController.hasInstance)return false;var h=blackboard.GetFpOrDefault(_OffsetKey,(FP)_offset,false);var d=blackboard.GetFpOrDefault(_durationKey,(FP)_duration,false);x.SetGraphicHolderHeightOffset(h,d,_audioSignalOnStop,_useGlobalPos);return true; }
        [Rva(0x1276680)] public ModifyGraphicHolderHeight() { throw new NoImpl(0x1276680); }
    }
}
