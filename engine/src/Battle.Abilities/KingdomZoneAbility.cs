using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class KingdomZoneAbility : AttachListenerToTileAbility
{
    public int _maxZoneCount;
    public string _zoneRangeId;
    public string _zoneAnchorEffectKey;
    public const string MAX_ZONE_COUNT_KEY = "max_zone_count";
    public List<Zone> m_zones;
    public HashSet<Tile> m_tilesBeforeCast;
    public HashSet<Tile> m_tilesToRelease;
    public int m_maxZoneCount;

    [Rva(0xfa4680)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfa4680); }
    [Rva(0xfa4580)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfa4580); }
    [Rva(0xfa44b0)] public override void DoAttach(Entity owner) { throw new NoImpl(0xfa44b0); }
    [Rva(0xfa4740)] public override void OnDetached() { throw new NoImpl(0xfa4740); }
    [Rva(0xfa4e00)] public override void Reset() { throw new NoImpl(0xfa4e00); }
    [Rva(0xfa3fe0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xfa3fe0); }
    [Rva(0xfa3f30)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xfa3f30); }
    [Rva(0xfa40a0)] public bool CastZoneAtTile(Tile anchor) { throw new NoImpl(0xfa40a0); }
    [Rva(0xfa4340)] public bool CheckTileInAnyZone(Tile tile) { throw new NoImpl(0xfa4340); }
    [Rva(0xfa4930)] public int RemoveZoneTiles(ICollection<Tile> tiles) { throw new NoImpl(0xfa4930); }
    [Rva(0xfa4860)] public int RemoveAllZones() { throw new NoImpl(0xfa4860); }
    [Rva(0xfa4ca0)] public void RemoveZone(Zone zone) { throw new NoImpl(0xfa4ca0); }
    [Rva(0xfa4f50)] public void _BeginZone() { throw new NoImpl(0xfa4f50); }
    [Rva(0xfa5210)] public void _EndZone() { throw new NoImpl(0xfa5210); }
    [Rva(0xfa5540)] public void _TrimToMaxZoneCount() { throw new NoImpl(0xfa5540); }
    [Rva(0xfa50f0)] public bool _CheckTileHeldByAnyZone(Tile tile) { throw new NoImpl(0xfa50f0); }
    [Rva(0xfa5610)] public static Act55SideBossManager _TryGetBossManager() { throw new NoImpl(0xfa5610); }
    [Rva(0xfa56c0)] public KingdomZoneAbility() { throw new NoImpl(0xfa56c0); }

    public partial class Zone
    {
        public List<Tile> tiles;

        [Rva(0xfb6470)] public Zone() { throw new NoImpl(0xfb6470); }
    }
}
