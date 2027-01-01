using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class RandomExtensions
{
    public static Dictionary<PRDEntityHash, int> s_prdMultiplierDict;

    [Rva(0x1adb160)] public static float Value(System.Random random) { return (float)random.NextDouble(); }
    [Rva(0x1adae90)] public static int Range(System.Random random, int min, int max) { return random.Next(min, max); }
    [Rva(0x1adaef0)] public static float Range(System.Random random, float min, float max) { return (float)random.NextDouble() * (max - min) + min; }
    [Rva(0x1adaf90)] public static double Range(System.Random random, double min, double max) { return random.NextDouble() * (max - min) + min; }
    [Rva(0x1adb000)] public static FP Range(System.Random random, FP min, FP max) { return (max - min) * (FP)(float)random.NextDouble() + min; }
    public static T Uniform<T>(System.Random random, IList<T> items) { if (items.Count == 1) return items[0]; return items[Range(random, 0, items.Count)]; }
    public static T Uniform<T>(System.Random random, IEnumerable<T> items)
    {
        using (IEnumerator<T> e = items.GetEnumerator())
        {
            // 484162e reads Current before the first MoveNext.
            T selected = e.Current;
            int count = 1;
            while (e.MoveNext())
            {
                ++count;
                if (Range(random, 0, count) == 0) selected = e.Current;
            }
            return selected;
        }
    }
    [Rva(0x1adaae0)] public static Vector2 RandomVector2(System.Random random, Vector2 randomRange) { return new Vector2(Range(random,-randomRange.x,randomRange.x),Range(random,-randomRange.y,randomRange.y)); }
    [Rva(0x1ada980)] public static Vector2 RandomVector2(System.Random random, Vector2 min, Vector2 max) { throw new NoImpl(0x1ada980); }
    [Rva(0x1adac60)] public static Vector3 RandomVector3(System.Random random, Vector3 randomRange) { throw new NoImpl(0x1adac60); }
    [Rva(0x1ada890)] public static Vector2 RandomDirectionV2(System.Random random) { throw new NoImpl(0x1ada890); }
    [Rva(0x1ada6c0)] public static bool Dice(System.Random random, float prob) { return MathUtil.GT(prob, 0f) && MathUtil.LE((float)random.NextDouble() + 0f, prob); }
    [Rva(0x1ada800)] public static bool Dice(System.Random random, FP prob) { return Dice(random, prob.AsFloat()); }
    public static void Shuffle<T>(System.Random random, IList<T> list) { Shuffle(random, list, list.Count); }
    public static void Shuffle<T>(System.Random random, IList<T> list, int count) { int c = list.Count; if (c < count) count = c; for (int i = 0; i < count; i++) { int j = Range(random, i, list.Count); T a = list[i]; T b = list[j]; list[i] = b; list[j] = a; } }
    public static void AdvancedShuffle<T>(System.Random random, IList<T> list, int selectCnt, int deckCnt, int offset) { throw new NoImpl(0x0); }
    public static T UniformWithWeight<T>(System.Random random, IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    public static T UniformWithWeight<T>(System.Random random, IList<T> items, Func<T, int> weightFunc) { throw new NoImpl(0x0); }
    public static IList<T> SortByWeight<T>(System.Random random, IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    [Rva(0x1ada260)] public static bool DicePRD(System.Random random, IPRDRandomEntity entity, PRDRandomCategory category, float baseProb, int maxMultiplier) { throw new NoImpl(0x1ada260); }
    [Rva(0x1adb0f0)] public static void ResetPRDRandom() { throw new NoImpl(0x1adb0f0); }
    static RandomExtensions() { } // .cctor 0x1adb1b0: static data is imported from original memory

    public enum PRDRandomCategory
    {
        UNKNOWN = 0,
        B_OBJECT_ABILITY = 1,
    }

    public partial struct PRDEntityHash
    {
        public PRDRandomCategory category;
        public int p1;
        public int p2;

        [Rva(0x1ada0d0)] public void AssignNextPriority(int p) { throw new NoImpl(0x1ada0d0); }
        [Rva(0x1ada230)] public PRDEntityHash(int p1) : this() { throw new NoImpl(0x1ada230); }
        [Rva(0x1ada220)] public PRDEntityHash(PRDRandomCategory category, int p1) : this() { throw new NoImpl(0x1ada220); }
        [Rva(0x1ada160)] public override string ToString() { throw new NoImpl(0x1ada160); }
    }

    public partial interface IPRDRandomEntity
    {
        PRDEntityHash GetPRDEntityHash(PRDRandomCategory category);
        int AllocatePRDEntitySubHash(PRDRandomCategory category, IPRDRandomEntity child);
        void ResetPRDEntity();
    }
}
