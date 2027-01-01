using System;

/// <summary>还没翻译的原版函数。rva 是原版地址，对应 engine/ref 里的 0x… 段落。</summary>
public sealed class NoImpl : Exception { public readonly int Rva; [ThreadStatic] public static NoImpl Hit; public NoImpl(int rva, string what) : base(what) { Rva = rva; Hit = this; } public NoImpl(int rva) : base("没翻译：0x" + rva.ToString("x")) { Rva = rva; Hit = this; } } // Hit：原版有的函数自己带 catch，会把它吞掉，核对时靠它知道
/// <summary>原版函数地址。逐函数核对靠它找到对应的方法，不要改也不要删。</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)] public sealed class RvaAttribute : Attribute { public readonly int Rva; public RvaAttribute(int rva) { Rva = rva; } }
/// <summary>只管画面、声音、界面的函数：方法体留空，不核对。</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)] public sealed class VisualAttribute : Attribute { }
