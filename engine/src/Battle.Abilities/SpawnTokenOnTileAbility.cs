using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SpawnTokenOnTileAbility : AbstractSpawnTokenOnTileAbility
{
    public bool _spawnSelf;
    public AdvancedCharacterInst _tokenToSpawn;
    public bool _checkBuildableType;
    public bool _addBuffsToSpawnedToken;
    public BuffData[] _buffsToToken;
    public bool _specifySide;
    public SideType _sideType;
    public List<string> _tileBlackList;
    public bool _forceSpawn;
    public bool _spawnLikePredefine;
    public BattleCharacterData m_tokenData;
    public bool m_processMark;

    public bool spawnSelf
    {
        [Rva(0xfaf9b0)] get { throw new NoImpl(0xfaf9b0); }
    }
    [Rva(0xfaf1f0)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfaf1f0); }
    [Rva(0xfaf2d0)] public override void DoSpawnOnTile(Tile tile) { throw new NoImpl(0xfaf2d0); }
    [Rva(0xfaf630)] public void _ConvertToBattleCharacterData() { throw new NoImpl(0xfaf630); }
    [Rva(0xfaf580)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfaf580); }
    [Rva(0xfaf880)] public SpawnTokenOnTileAbility() { throw new NoImpl(0xfaf880); }
}
