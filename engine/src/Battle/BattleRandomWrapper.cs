using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleRandomWrapper : IBattleRandom
{
    public System.Random m_random;

    [Rva(0x94b7f0)] public BattleRandomWrapper() { throw new NoImpl(0x94b7f0); }
    [Rva(0x94b720)] public BattleRandomWrapper(int randomSeed) { throw new NoImpl(0x94b720); }
    [Rva(0x94b630)] public void Reset() { throw new NoImpl(0x94b630); }
    [Rva(0x94b5b0)] public void Reset(int randomSeed) { throw new NoImpl(0x94b5b0); }
    [Rva(0x94b6a0)] public float Value() { throw new NoImpl(0x94b6a0); }
    [Rva(0x94ae70)] public int Next() { throw new NoImpl(0x94ae70); }
    [Rva(0x94add0)] public int Next(int maxValue) { throw new NoImpl(0x94add0); }
    [Rva(0x94af00)] public int Next(int minValue, int maxValue) { throw new NoImpl(0x94af00); }
    [Rva(0x94ad40)] public double NextDouble() { throw new NoImpl(0x94ad40); }
    [Rva(0x94b370)] public int Range(int min, int max) { return m_random.Next(min, max); }
    [Rva(0x94b430)] public float Range(float min, float max) { return (float)m_random.NextDouble() * (max - min) + min; }
    [Rva(0x94b4f0)] public double Range(double min, double max) { throw new NoImpl(0x94b4f0); }
    [Rva(0x94b2b0)] public FP Range(FP min, FP max) { throw new NoImpl(0x94b2b0); }
    [Rva(0x94b050)] public Vector2 RandomVector2(Vector2 vector2) { var random = m_random;
        float x = (float)random.NextDouble() * (vector2.x - -vector2.x) + -vector2.x;
        float y = (float)random.NextDouble() * (vector2.y - -vector2.y) + -vector2.y;
        return new Vector2(x, y); }
    [Rva(0x94b0f0)] public Vector2 RandomVector2(Vector2 min, Vector2 max) { throw new NoImpl(0x94b0f0); }
    [Rva(0x94b1c0)] public Vector3 RandomVector3(Vector3 randomRange) { throw new NoImpl(0x94b1c0); }
    [Rva(0x94afc0)] public Vector2 RandomDirectionV2() { throw new NoImpl(0x94afc0); }
    [Rva(0x94aca0)] public bool Dice(float prob) { throw new NoImpl(0x94aca0); }
    [Rva(0x94ac00)] public bool Dice(FP prob) { return RandomExtensions.Dice(m_random, (float)prob); }
    public void Shuffle<T>(IList<T> list) { RandomExtensions.Shuffle(m_random, list); }
    public void Shuffle<T>(IList<T> list, int count) { RandomExtensions.Shuffle(m_random, list, count); }
    public void AdvancedShuffle<T>(IList<T> list, int selectCnt, int deckCnt, int offset) { throw new NoImpl(0x0); }
    public T UniformWithWeight<T>(IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    public T UniformWithWeight<T>(IList<T> items, Func<T, int> weightFunc) { throw new NoImpl(0x0); }
    public T Uniform<T>(IList<T> items) { return RandomExtensions.Uniform(m_random, items); }
    public IList<T> SortByWeight<T>(IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    [Rva(0x94ab20)] public bool DicePRD(RandomExtensions.IPRDRandomEntity entity, RandomExtensions.PRDRandomCategory category, float baseProb, int maxMultiplier) { throw new NoImpl(0x94ab20); }
}
