using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.AutoChess;

public partial class AutoChessRandomWrapper : IBattleRandom
{
    public const uint HASH_BUCKET_COUNT = 61;
    public AutoChessRandom m_random;
    public AutoChessMapAreaManager m_mapAreaManager;
    public Context m_context;
    public ListDict<int, uint> m_hashOffset;

    public AutoChessMapAreaManager mapAreaManager
    {
        [Rva(0xc54ad0)] get { throw new NoImpl(0xc54ad0); }
    }
    [Rva(0xc548b0)] public AutoChessRandomWrapper(int randomSeed) { throw new NoImpl(0xc548b0); }
    [Rva(0xc53f80)] public void Reset() { throw new NoImpl(0xc53f80); }
    [Rva(0xc53e20)] public void Reset(int randomSeed) { throw new NoImpl(0xc53e20); }
    [Rva(0xc54550)] public void _EnsureRandomCache(uint hash) { throw new NoImpl(0xc54550); }
    [Rva(0xc54830)] public static uint _Mix(uint hash, uint value) { throw new NoImpl(0xc54830); }
    [Rva(0xc54760)] public static uint _MixDouble(uint hash, double value) { throw new NoImpl(0xc54760); }
    [Rva(0xc54170)] public uint _CalculateHash(RandomType randomType, double param1, double param2, double param3, double param4) { throw new NoImpl(0xc54170); }
    [Rva(0xc54670)] public uint _GetHashOffsetByMapLayer(int mapLayer) { throw new NoImpl(0xc54670); }
    [Rva(0xc540c0)] public float Value() { throw new NoImpl(0xc540c0); }
    [Rva(0xc53530)] public int Next() { throw new NoImpl(0xc53530); }
    [Rva(0xc53460)] public int Next(int maxValue) { throw new NoImpl(0xc53460); }
    [Rva(0xc53360)] public int Next(int minValue, int maxValue) { throw new NoImpl(0xc53360); }
    [Rva(0xc532a0)] public double NextDouble() { throw new NoImpl(0xc532a0); }
    [Rva(0xc53d30)] public int Range(int min, int max) { throw new NoImpl(0xc53d30); }
    [Rva(0xc53c40)] public float Range(float min, float max) { throw new NoImpl(0xc53c40); }
    [Rva(0xc53b50)] public double Range(double min, double max) { throw new NoImpl(0xc53b50); }
    [Rva(0xc53a00)] public FP Range(FP min, FP max) { throw new NoImpl(0xc53a00); }
    [Rva(0xc537d0)] public Vector2 RandomVector2(Vector2 vector2) { throw new NoImpl(0xc537d0); }
    [Rva(0xc536a0)] public Vector2 RandomVector2(Vector2 min, Vector2 max) { throw new NoImpl(0xc536a0); }
    [Rva(0xc538c0)] public Vector3 RandomVector3(Vector3 vec3) { throw new NoImpl(0xc538c0); }
    [Rva(0xc535f0)] public Vector2 RandomDirectionV2() { throw new NoImpl(0xc535f0); }
    [Rva(0xc531d0)] public bool Dice(float prob) { throw new NoImpl(0xc531d0); }
    [Rva(0xc530c0)] public bool Dice(FP prob) { throw new NoImpl(0xc530c0); }
    public void Shuffle<T>(IList<T> list) { throw new NoImpl(0x0); }
    public void Shuffle<T>(IList<T> list, int count) { throw new NoImpl(0x0); }
    public void AdvancedShuffle<T>(IList<T> list, int selectCnt, int deckCnt, int offset) { throw new NoImpl(0x0); }
    public T UniformWithWeight<T>(IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    public T UniformWithWeight<T>(IList<T> items, Func<T, int> weightFunc) { throw new NoImpl(0x0); }
    public T Uniform<T>(IList<T> items) { throw new NoImpl(0x0); }
    public IList<T> SortByWeight<T>(IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    [Rva(0xc52f90)] public bool DicePRD(RandomExtensions.IPRDRandomEntity entity, RandomExtensions.PRDRandomCategory category, float baseProb, int maxMultiplier) { throw new NoImpl(0xc52f90); }
    protected AutoChessRandomWrapper() { } // Placeholder: for subclasses and for loading snapshots

    public partial class AutoChessRandom {
    } // Empty shell: not translated

    public enum RandomType {
    } // Empty shell: not translated
}
