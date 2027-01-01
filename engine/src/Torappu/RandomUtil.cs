using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class RandomUtil
{
    public static float value
    {
        [Rva(0x6a95100)] get { throw new NoImpl(0x6a95100); }
    }
    public static T Uniform<T>(IList<T> items) { throw new NoImpl(0x0); }
    public static T UniformExcept<T>(IList<T> items, T except) { throw new NoImpl(0x0); }
    public static T UniformExceptIndex<T>(IList<T> items, int index) { throw new NoImpl(0x0); }
    public static T UniformWithWeight<T>(IList<T> items) where T : IItemWithWeight { throw new NoImpl(0x0); }
    public static T UniformWithWeight<T>(IList<T> items, T except) where T : class, IItemWithWeight { throw new NoImpl(0x0); }
    [Rva(0x6a94e40)] public static Vector2 RandomVector2(Vector2 randomRange) { throw new NoImpl(0x6a94e40); }
    [Rva(0x6a95000)] public static Vector3 RandomVector3(Vector3 randomRange) { throw new NoImpl(0x6a95000); }
    [Rva(0x6a94ea0)] public static Vector2 RandomVector2(Vector2 a, Vector3 b) { throw new NoImpl(0x6a94ea0); }
    [Rva(0x6a94f20)] public static Vector3 RandomVector3(Vector3 a, Vector3 b) { throw new NoImpl(0x6a94f20); }
    [Rva(0x6a94bb0)] public static Vector2 RandomDirectionV2() { throw new NoImpl(0x6a94bb0); }
    [Rva(0x6a94b00)] public static bool Dice(float prob) { throw new NoImpl(0x6a94b00); }
    [Rva(0x6a95090)] public static int Range(int min, int max) { return min <= max ? UnityEngine.Random.Range(min, max) : UnityEngine.Random.Range(max, min); }
    [Rva(0x6a950e0)] public static float Range(float min, float max) { return max >= min ? UnityEngine.Random.Range(min, max) : UnityEngine.Random.Range(max, min); }
    [Rva(0x6a950b0)] public static float Range(Vector2 range) { return range.y >= range.x ? UnityEngine.Random.Range(range.x, range.y) : UnityEngine.Random.Range(range.y, range.x); }
    public static void Shuffle<T>(IList<T> list) { throw new NoImpl(0x0); }
    public static void Shuffle<T>(IList<T> list, int count) { throw new NoImpl(0x0); }
    public static void Shuffle<T>(IList<T> list, int count, int offset) { throw new NoImpl(0x0); }
    [Rva(0x6a94cc0)] public static double RandomNormal(double miu, double sigma) { throw new NoImpl(0x6a94cc0); }
}
