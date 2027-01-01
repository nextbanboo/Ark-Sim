using System;

/// <summary>An original function that is not translated yet. rva is its address in the original</summary>
public sealed class NoImpl : Exception { public readonly int Rva; [ThreadStatic] public static NoImpl Hit; public NoImpl(int rva, string what) : base(what) { Rva = rva; Hit = this; } public NoImpl(int rva) : base((Lang.En ? "not translated: 0x" : "没翻译：0x") + rva.ToString("x")) { Rva = rva; Hit = this; } } // Hit: some original functions have their own catch and would swallow this, so the checker uses it to know it was thrown
/// <summary>Address of the original function. The function checker uses it to find the matching method; do not change or remove it.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)] public sealed class RvaAttribute : Attribute { public readonly int Rva; public RvaAttribute(int rva) { Rva = rva; } }
/// <summary>Graphics, sound or UI only: the body is left empty and not checked.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)] public sealed class VisualAttribute : Attribute { }
