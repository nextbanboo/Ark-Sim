using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial struct PropertyPath : IEquatable<PropertyPath>
{
    public const int MAX_LENGTH = 4;
    public int lengthMinusOne;
    public string key0;
    public string key1;
    public string key2;
    public string key3;

    public int length
    {
        [Rva(0xd7eab0)] get { throw new NoImpl(0xd7eab0); }
        [Rva(0xd7eac0)] set { throw new NoImpl(0xd7eac0); }
    }
    public bool isEmpty
    {
        [Rva(0xd7e9d0)] get { throw new NoImpl(0xd7e9d0); }
    }
    public static PropertyPath empty
    {
        [Rva(0xd7e910)] get { throw new NoImpl(0xd7e910); }
    }
    [Rva(0xd7e690)] public PropertyPath TrimFirstKey() { throw new NoImpl(0xd7e690); }
    [Rva(0xd7df10)] public PropertyPath Concat(string another, bool isPrefix) { throw new NoImpl(0xd7df10); }
    [Rva(0xd7dce0)] public PropertyPath Concat(PropertyPath another, bool isPrefix) { throw new NoImpl(0xd7dce0); }
    [Rva(0xd7e780)] public PropertyPath(string key0) : this() { throw new NoImpl(0xd7e780); }
    [Rva(0xd7e740)] public PropertyPath(string key0, string key1) : this() { throw new NoImpl(0xd7e740); }
    [Rva(0xd7e8b0)] public PropertyPath(string key0, string key1, string key2) : this() { throw new NoImpl(0xd7e8b0); }
    [Rva(0xd7e830)] public PropertyPath(string key0, string key1, string key2, string key3) : this() { throw new NoImpl(0xd7e830); }
    [Rva(0xd7e570)] public override string ToString() { throw new NoImpl(0xd7e570); }
    [Rva(0xd7e370)] public static PropertyPath Parse(string stringValue) { throw new NoImpl(0xd7e370); }
    [Rva(0xd7e110)] public bool Equals(PropertyPath other) { throw new NoImpl(0xd7e110); }
    [Rva(0xd7e060)] public override bool Equals(object obj) { throw new NoImpl(0xd7e060); }
    [Rva(0xd7e2c0)] public override int GetHashCode() { throw new NoImpl(0xd7e2c0); }
}
