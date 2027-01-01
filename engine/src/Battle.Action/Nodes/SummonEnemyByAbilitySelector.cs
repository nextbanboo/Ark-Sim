using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemyByAbilitySelector : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public bool _useTargetAbilitySelector;
        public ActionTargetType _target;
        public string _abilityName;
        public string[] _enemyKeys;
        public string _getEnemyKeysFromBB;
        public ListAccessMode _listAccessMode;
        public int _summonCount;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _waitTime;
        public float _spawnOffset;
        public bool _noEndPosition;
        public List<BuffData> _buffs;
        public List<BuffData> _buffsUseTargetAsSource;
        public List<string> m_enemyKeys;

        public override SourceType allowedSource
        {
            [Rva(0x11ec310)] get { return SourceType.ALL; }
        }
        [Rva(0x11ec000)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11ec000); }
        [Rva(0x11eb550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11eb550); }
        [Rva(0x11ec0b0)] public string GetEnemyKey(Blackboard blackboard) { throw new NoImpl(0x11ec0b0); }
        [Rva(0x11ec250)] public SummonEnemyByAbilitySelector() { throw new NoImpl(0x11ec250); }

        public enum ListAccessMode
        {
            Loop = 0,
            Random = 1,
        }
    }
}
