using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct Undefinable<T> : IUndefinable
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(Undefinable<T>));
    public static Undefinable<T> DEFAULT;
    public bool m_defined;
    public T m_value;

    public bool FBOnly_m_defined
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public T FBOnly_m_value
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public bool isDefined
    {
        get { throw new NoImpl(0x0); }
        set { throw new NoImpl(0x0); }
    }
    public T value
    {
        get { throw new NoImpl(0x0); }
        set { m_value=value;m_defined=true; }
    }
    public object GetValue() { throw new NoImpl(0x0); }
    public override string ToString() { throw new NoImpl(0x0); }
    public Undefinable(bool defined, T value) : this() { throw new NoImpl(0x0); }
    public static implicit operator Undefinable<T>(T value) { throw new NoImpl(0x0); }
    static Undefinable() { } // .cctor 0x0: static data is imported from original memory
}
