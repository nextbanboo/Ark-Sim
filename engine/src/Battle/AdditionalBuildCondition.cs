using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct AdditionalBuildCondition
{
    public static AdditionalBuildCondition DEFAULT;
    public static AdditionalBuildCondition NONE;
    public static AdditionalBuildCondition ALL;
    public BuildableType additionalBuildableType;
    public AdvancedBuildableMask additionalAdvancedBuildableMask;
    public bool excludeNoTargetTile;
    public bool excludeOccupiedByWalkEnemy;
    public bool allowWalkEnemyInHostRange;
    public bool checkManuallyBuildableType;
    public BuildableType manuallyBuildableType;
    public int dynamicBuildConditionMask;
    public TileTypesMask ignoreBuildableTypeTileTypes;

    static AdditionalBuildCondition() { } // .cctor 0xb50f90: static data is imported from original memory
}
