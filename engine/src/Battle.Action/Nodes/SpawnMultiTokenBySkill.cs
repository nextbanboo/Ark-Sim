using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnMultiTokenBySkill : ActionNode, IEffectSource, IBuffSource
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _ignoreSourceType;
        public bool _ignoreTargetType;
        public bool _usePosByBB;
        public string _colKey;
        public string _rowKey;
        public bool _spawnTokenFromCards;
        public bool _readDataFromBlackboard;
        public bool _refreshTokenCardCooldown;
        public bool _useTokenKeyDirectly;
        public bool _forceSpawn;
        public string _spawnTokenKey;
        public bool _respawnSameToken;
        public AdvancedCharacterInst _tokenToSpawn;
        public bool _specifierSideType;
        public bool _specifierRelativeSideType;
        public SideType _spawnedTokenSideType;
        public bool _specifierPlayerSideType;
        public PlayerSide _playerSide;
        public bool _checkBuildableType;
        public string _tileEffect;
        public bool _createEffectOnTokenTile;
        public bool _ignoreAdvancedBuildableMask;
        public List<BuffData> _buffs;
        public string _abilityName;

        public bool spawnTokenFromCards
        {
            [Rva(0x11e5960)] get { return _spawnTokenFromCards; }
        }
        public bool notSpawnTokenFromCards
        {
            [Rva(0x11e5900)] get { return _spawnTokenFromCards == false; }
        }
        public bool hasTileEffect
        {
            [Rva(0x11e58a0)] get { throw new NoImpl(0x11e58a0); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11e5840)] get { return SourceType.ALL; }
        }
        [Rva(0x11e49d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e49d0); }
        [Rva(0x11e56c0)] public SideType _SpecifySide(SideType sourceType) { throw new NoImpl(0x11e56c0); }
        [Rva(0x11e5620)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11e5620); }
        [Rva(0x11e5570)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11e5570); }
        [Rva(0x11e5740)] public SpawnMultiTokenBySkill() { throw new NoImpl(0x11e5740); }
    }
}
