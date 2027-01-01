using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TileData
{
    public string tileKey;
    public HeightType heightType;
    public BuildableType buildableType;
    public MotionMask passableMask;
    public PlayerSideMask playerSideMask;
    public Torappu.Battle.AdvancedBuildableMask advancedBuildableMask;
    public List<Blackboard.DataPair> blackboard;
    public MapEffectData[] effects;

    [Rva(0x247bd70)] public TileData DeepClone() { throw new NoImpl(0x247bd70); }
    [Rva(0x247c040)] public TileData() { throw new NoImpl(0x247c040); }

    public enum HeightType
    {
        LOWLAND = 0,
        HIGHLAND = 1,
        E_NUM = 2,
    }

    public enum HeightTypeMask
    {
        NONE = 0,
        LOWLAND = 1,
        HIGHLAND = 2,
        ALL = 3,
    }
}
