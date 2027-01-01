using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTokenOnTargetTileWithCondition : ActionNode, IEffectSource, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public AdvancedCharacterInst _tokenToSpawn;
        public bool _specifierSideType;
        public SideType _spawnedTokenSideType;
        public bool _checkBuildableType;
        public string _tileEffect;
        public bool _tileFromBlackboard;
        public List<BuffData> _buffs;
        public TileSelector.Options _options;
        public string _tileBlackList;
        public string _tileBlackListKey;

        public override SourceType allowedSource
        {
            [Rva(0x12910b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1290920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1290920); }
        [Rva(0x1290f60)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1290f60); }
        [Rva(0x1290de0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1290de0); }
        [Rva(0x1291000)] public SpawnTokenOnTargetTileWithCondition() { throw new NoImpl(0x1291000); }
    }
}
