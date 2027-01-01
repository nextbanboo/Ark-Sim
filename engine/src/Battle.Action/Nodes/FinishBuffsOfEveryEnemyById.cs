using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuffsOfEveryEnemyById : ActionNode
    {
        public string _buffKey;
        public bool _loadFromBlackboard;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;
        public bool _checkBuffSource;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x125eca0)] get { return SourceType.ALL; }
        }
        [Rva(0x125e990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var key = _buffKey;
            if (_loadFromBlackboard) key = blackboard.GetStringOrDefault("buff_key", _buffKey, true);
            foreach (var enemy in BattleController.instance.unitManager.enemies)
            {
                if (!_checkBuffSource) { enemy.RemoveBuffs(key, _decCntIfStack, _updateOverrideMap, 1, null); continue; }
                var source = GetActionTarget(ref snapshot, _source);
                if (source != null) enemy.RemoveBuffsByBuffSource(source, _buffKey, true);
            }
            return true; }
        [Rva(0x125ec30)] public FinishBuffsOfEveryEnemyById() { throw new NoImpl(0x125ec30); }
    }
}
