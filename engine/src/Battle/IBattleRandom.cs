using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IBattleRandom
{
    void Reset();
    void Reset(int randomSeed);
    float Value();
    int Next();
    int Next(int maxValue);
    int Next(int minValue, int maxValue);
    double NextDouble();
    int Range(int min, int max);
    float Range(float min, float max);
    double Range(double min, double max);
    FP Range(FP min, FP max);
    Vector2 RandomVector2(Vector2 vector2);
    Vector2 RandomVector2(Vector2 min, Vector2 max);
    Vector3 RandomVector3(Vector3 randomRange);
    Vector2 RandomDirectionV2();
    bool Dice(float prob);
    bool Dice(FP prob);
    void Shuffle<T>(IList<T> list);
    void Shuffle<T>(IList<T> list, int count);
    void AdvancedShuffle<T>(IList<T> list, int selectCnt, int deckCnt, int offset);
    T UniformWithWeight<T>(IList<T> items) where T : IItemWithWeight;
    T UniformWithWeight<T>(IList<T> items, Func<T, int> weightFunc);
    T Uniform<T>(IList<T> items);
    IList<T> SortByWeight<T>(IList<T> items) where T : IItemWithWeight;
    bool DicePRD(RandomExtensions.IPRDRandomEntity entity, RandomExtensions.PRDRandomCategory category, float baseProb, int maxMultiplier);
}
