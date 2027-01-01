using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ActionId : IEquatable<SandboxV3ActionId>
{
    public int subSchedulerI;
    public int waveI;
    public int fragmentI;
    public int actionI;

    public virtual Type EqualityContract
    {
        [Rva(0x2263130)] get { throw new NoImpl(0x2263130); }
    }
    [Rva(0x22631f0)] public static implicit operator SandboxV3ActionId(LevelData.ActionID actionId) { throw new NoImpl(0x22631f0); }
    [Rva(0x22631b0)] public static explicit operator LevelData.ActionID(SandboxV3ActionId actionId) { throw new NoImpl(0x22631b0); }
    [Rva(0x2262de0)] public override string ToString() { throw new NoImpl(0x2262de0); }
    [Rva(0x2262c30)] public virtual bool PrintMembers(System.Text.StringBuilder builder) { throw new NoImpl(0x2262c30); }
    [Rva(0x2263270)] public static bool operator !=(SandboxV3ActionId r1, SandboxV3ActionId r2) { throw new NoImpl(0x2263270); }
    [Rva(0x2263190)] public static bool operator ==(SandboxV3ActionId r1, SandboxV3ActionId r2) { throw new NoImpl(0x2263190); }
    [Rva(0x2262910)] public override int GetHashCode() { throw new NoImpl(0x2262910); }
    [Rva(0x2262680)] public override bool Equals(object obj) { throw new NoImpl(0x2262680); }
    [Rva(0x2262720)] public virtual bool Equals(SandboxV3ActionId other) { throw new NoImpl(0x2262720); }
    [Rva(0x2263060)] public virtual SandboxV3ActionId _Clone__() { throw new NoImpl(0x2263060); }
    [Rva(0x22630e0)] public SandboxV3ActionId(SandboxV3ActionId original) { throw new NoImpl(0x22630e0); }
    [Rva(0x52acc0)] public SandboxV3ActionId() { }
}
