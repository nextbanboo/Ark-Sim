using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RuneData
{
    public string key;
    public Selector selector;
    public Blackboard blackboard;
    public bool m_inited;

    [Rva(0x2574160)] public void InitIfNot() { throw new NoImpl(0x2574160); }
    [Rva(0x2574070)] public RuneData Duplicate() { throw new NoImpl(0x2574070); }
    [Rva(0x2573fb0)] public static RuneData CreateFromLegacy(LegacyInLevelRuneData legacyData) { throw new NoImpl(0x2573fb0); }
    [Rva(0x2574570)] public void _PopulateAdditionalMasksFromBlackboard() { throw new NoImpl(0x2574570); }
    [Rva(0x2574190)] public void _PopulateAdditionalFiltersFromBlackboard() { throw new NoImpl(0x2574190); }
    [Rva(0x2574410)] public void _PopulateAdditionalFiltersFromBlackboard(string key, ref List<string> filter) { throw new NoImpl(0x2574410); }
    [Rva(0x2574850)] public RuneData() { throw new NoImpl(0x2574850); }

    public partial class Selector
    {
        public ProfessionCategory professionMask;
        public BuildableType buildableMask;
        public PlayerSideMask playerSideMask;
        public MapLayerMask mapLayerMask;
        public Torappu.Battle.SideType sideType;
        public List<string> charIdFilter;
        public List<string> charIdExcludeFilter;
        public List<string> enemyIdFilter;
        public List<string> enemyIdExcludeFilter;
        public List<string> enemyLevelTypeFilter;
        public List<string> enemyActionHiddenGroupFilter;
        public List<string> skillIdFilter;
        public List<string> tileKeyFilter;
        public List<string> groupTagFilter;
        public List<string> filterTagFilter;
        public List<string> filterTagExcludeFilter;
        public List<string> subProfessionExcludeFilter;
        public List<string> mapTagFilter;
        public TileData.HeightTypeMask heightTypeMask;

        [Rva(0x257a270)] public Selector Duplicate() { throw new NoImpl(0x257a270); }
        [Rva(0x257a730)] public Selector() { throw new NoImpl(0x257a730); }
    }
}
