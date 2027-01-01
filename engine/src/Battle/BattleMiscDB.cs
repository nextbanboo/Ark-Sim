using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleMiscDB : Torappu.DB.ConstTable<BattleMiscData, BattleMiscDB>
{
    [Rva(0xb6c9f0)] public bool TryGetSceneId(string levelId, out LevelScenePair levelScenePair) { throw new NoImpl(0xb6c9f0); }
    [Rva(0xb6c5a0)] public List<string> GetEffectBlackListOrNull(string skillId) { throw new NoImpl(0xb6c5a0); }
    [Rva(0xb6c920)] public bool TryGetParticleEffectManagerConfig(string activityId, out ParticleEffectManagerConfig config) { throw new NoImpl(0xb6c920); }
    [Rva(0xb6c6e0)] public TileTypesMask GetTileTypesMask(string tileKey) { TileTypesMask mask=(TileTypesMask)1;foreach(var pair in data.tileTypeDict){if(pair.Value.Contains(tileKey)&&Enum.TryParse<TileTypesMask>(pair.Key,out var bit))mask|=bit;}return mask; }
    [Rva(0xb6c540)] public void EditorGrabMapPreviewPath() { }
    [Rva(0xb6c4e0)] public void EditorCollectBlackList(Dictionary<string, List<string>> blacklist) { }
    [Rva(0xb6caf0)] public BattleMiscDB() { throw new NoImpl(0xb6caf0); }
}
