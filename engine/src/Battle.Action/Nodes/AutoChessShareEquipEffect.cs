using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessShareEquipEffect : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public TargetOptions _targetOptions;
        public string _aliasPrefix;
        public string[] _excludeEquips;
        public string _filterItemLevelBb;
        public string _targetsCacheKey;
        public const string TARGETS_SPLIT_STRING = ",";
        public int m_chessInstId;

        public override SourceType allowedSource
        {
            [Rva(0x10d68b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d52b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d52b0); }
        [Rva(0x10d66d0)] public bool _TargetValidator(Entity targetE, Character source) { throw new NoImpl(0x10d66d0); }
        [Rva(0x10d62d0)] public void _ShareGlobalBuff(List<Entity> targets, string globalBuffKey, Blackboard blackboard, string alias) { throw new NoImpl(0x10d62d0); }
        [Rva(0x10d5e70)] public static bool _GlobalBuffTargetVerify(Unit unit, Blackboard blackboard) { throw new NoImpl(0x10d5e70); }
        [Rva(0x10d6000)] public void _ShareDynamicAbility(List<Entity> targets, string abilityKey, Blackboard blackboard, string alias) { throw new NoImpl(0x10d6000); }
        [Rva(0x10d6850)] public AutoChessShareEquipEffect() { throw new NoImpl(0x10d6850); }
    }
}
