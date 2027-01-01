using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BakeMuzzleUtil
{
    [Rva(0x68d000)] public static bool TryLoadBakeMuzzleData(string dataPath, out BakedSpineData bakedSpineData) { bakedSpineData = null; if (!_TryLoadBakedSpineDataAsset(dataPath, out var asset)) return false; bakedSpineData = _ParseBakedSpineData(asset); return bakedSpineData != null; }
    [Rva(0x68d300)] public static BakedSpineData _ParseBakedSpineData(TextAsset textAsset) { throw new NoImpl(0x68d300); }
    [Rva(0x68d3e0)] public static bool _TryLoadBakedSpineDataAsset(string path, out TextAsset bakedDataAsset) {
        bakedDataAsset = null; if (string.IsNullOrEmpty(path) || !ArtCollection.hasInstance || !Torappu.Resource.ResourceManager.CheckExists(path)) return false;
        bakedDataAsset = ArtCollection.instance.LoadAsset<TextAsset>(path); return bakedDataAsset != null;
    }
    [Rva(0x68ce40)] public static Quaternion SafeLerpQuaternion(Quaternion quat1, Quaternion quat2, float ratio) { if (quat1.x == 0f && quat1.y == 0f && quat1.z == 0f && quat1.w == 0f) quat1 = Quaternion.identity; if (quat2.x == 0f && quat2.y == 0f && quat2.z == 0f && quat2.w == 0f) quat2 = Quaternion.identity; return Quaternion.Lerp(quat1, quat2, ratio); }
}
