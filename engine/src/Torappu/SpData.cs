using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SpData
{
    public static SpData DEFAULT;
    public SpType spType;
    public ItemBundle[] levelUpCost;
    public float[] m_incrementsForAllSpTypes;

    public int maxSp
    {
        [Rva(0x257c2c0)] get { throw new NoImpl(0x257c2c0); }
    }
    public bool inited
    {
        [Rva(0x257c240)] get { return m_incrementsForAllSpTypes != null; }
    }
    public float[] incrementsForAllSpTypes
    {
        [Rva(0x257c1d0)] get { return m_incrementsForAllSpTypes; }
    }
    [Rva(0x257bcf0)] public static SpData GetDefault() { DEFAULT.Init(null); return DEFAULT; }
    [Rva(0x257bda0)] public void Init(Blackboard blackboard) { throw new NoImpl(0x257bda0); }
    [Rva(0x257ba60)] public static SpData CreateFrom(LevelData.EnemyData.ESpData eSpData, Blackboard blackboard) { throw new NoImpl(0x257ba60); }
    [Rva(0x257bc10)] public SpData Duplicate() { throw new NoImpl(0x257bc10); }
    [Rva(0x257c090)] public SpData() { throw new NoImpl(0x257c090); }
    static SpData() { } // .cctor 0x257c010: static data is imported from original memory
}
