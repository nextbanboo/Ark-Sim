using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DiceByBuffKeys : ActionNode
    {
        public string _buffKey;
        public string _probKey;
        public bool _isReverseProb;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11b2a70)] get { return SourceType.ALL; }
        }
        [Rva(0x11b2780)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType);if(e==null||string.IsNullOrEmpty(_buffKey))return false;var p=e.GetBuffValueMultiplierByKeyFromAllBuffs(_buffKey,_probKey,out int cnt,_isReverseProb?_ReverseProb:null);return cnt>0&&BattleController.randomImp.Dice(p); }
        [Rva(0x11b2940)] public FP _ReverseProb(FP prob) { return (FP)1-prob; }
        [Rva(0x11b29e0)] public DiceByBuffKeys() { throw new NoImpl(0x11b29e0); }
    }
}
