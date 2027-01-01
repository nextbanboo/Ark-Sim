using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuffsOfEveryCharacterById : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;
        public bool _checkBuffSource;
        public ActionTargetType _sourceType;
        public bool _alsoClearNullSource;

        public override SourceType allowedSource
        {
            [Rva(0x125e930)] get { return SourceType.ALL; }
        }
        [Rva(0x125e620)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var k=_loadFromBlackboard?blackboard.GetStringOrDefault("buff_key",_buffKey,true):_buffKey;foreach(var c in BattleController.instance.unitManager.characters){if(_checkBuffSource){var s=GetActionTarget(ref snapshot,_sourceType);if(s==null)return true;c.RemoveBuffsByBuffSource(s,k,_alsoClearNullSource);}else c.RemoveBuffs(k,_decCntIfStack,_updateOverrideMap,1,null);}return true; }
        [Rva(0x125e8d0)] public FinishBuffsOfEveryCharacterById() { throw new NoImpl(0x125e8d0); }
    }
}
