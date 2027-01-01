using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class ObjectPoolUtils
{
    [Rva(0x26a0350)] public static Hypergryph.ToolKits.GenericPool<System.Text.StringBuilder>.Ref GetStringBuilder() { throw new NoImpl(0x26a0350); }
    [Rva(0x26a0480)] public static void _ResetStringBuilder(System.Text.StringBuilder inst) { throw new NoImpl(0x26a0480); }
    public static Hypergryph.ToolKits.GenericPool<List<T>>.Ref GetList<T>() { return GenericListPool<T>.Get(); }
    public static Hypergryph.ToolKits.GenericPool<List<T>>.Ref GetList<T>(out List<T> result) { return GenericListPool<T>.Get(out result); }
    public static void _ResetList<T>(List<T> inst) { throw new NoImpl(0x0); }
    public static Hypergryph.ToolKits.GenericPool<Dictionary<TKey, TValue>>.Ref GetDict<TKey, TValue>() { throw new NoImpl(0x0); }
    public static void _ResetDict<TKey, TValue>(Dictionary<TKey, TValue> inst) { throw new NoImpl(0x0); }
    [Rva(0x26a0280)] public static Hypergryph.ToolKits.GenericPool<Blackboard>.Ref GetBlackboard() { throw new NoImpl(0x26a0280); }
    [Rva(0x26a0420)] public static void _ResetBlackboard(Blackboard blackboard) { throw new NoImpl(0x26a0420); }
}
