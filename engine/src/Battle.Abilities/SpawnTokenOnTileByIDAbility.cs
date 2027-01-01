using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SpawnTokenOnTileByIDAbility : AbstractSpawnTokenOnTileAbility
{
    public string _tokenId;
    public bool _addBuffsIfOverlay;
    public BuffData[] _buffsToExistToken;
    public bool _addBuffsToSpawnedToken;
    public BuffData[] _buffsToToken;
    public bool _refreshTokenCardCooldown;
    public bool _useOwnerHost;
    public bool _useOwnerDirection;
    public bool _checkTokenMaxDeployCnt;
    public bool _forceSpawn;

    public bool addBuffsIfOverlay
    {
        [Rva(0xfb00b0)] get { return _addBuffsIfOverlay; }
    }
    [Rva(0xfafa10)] public override void DoSpawnOnTile(Tile tile) { throw new NoImpl(0xfafa10); }
    [Rva(0xfaff30)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xfaff30); }
    [Rva(0xfb0000)] public SpawnTokenOnTileByIDAbility() { throw new NoImpl(0xfb0000); }
}
