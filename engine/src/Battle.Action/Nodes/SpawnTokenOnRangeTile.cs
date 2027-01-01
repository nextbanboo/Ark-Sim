using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenOnRangeTile : ActionNode, IBuffSource, ICreateBuffNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public AdvancedCharacterInst _tokenToSpawn;
        public bool _checkBuildableType;
        public string _tileEffect;
        public bool _tileHoldEffect;
        public string _rangeId;
        public bool _force;
        public bool _spawnOnRandomTiles;
        public int _spawnCnt;
        public List<BuffData> _buffToToken;
        public bool _checkPassableMask;
        public MotionMask _passableMask;

        public override SourceType allowedSource
        {
            [Rva(0x1290800)] get { return SourceType.ALL; }
        }
        public bool spawnOnRandomTiles
        {
            [Rva(0x12908c0)] get { return _spawnOnRandomTiles; }
        }
        public bool checkPassableMask
        {
            [Rva(0x1290860)] get { return _checkPassableMask; }
        }
        [Rva(0x128ff90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128ff90); }
        [Rva(0x12905f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x12905f0); }
        [Rva(0x12906a0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x12906a0); }
        [Rva(0x1290740)] public SpawnTokenOnRangeTile() { throw new NoImpl(0x1290740); }
    }
}
