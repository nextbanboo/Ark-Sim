using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct ValueBundle
{
    public static ValueBundle EMPTY;
    public long intVal;
    public double floatVal;
    public string strVal;
    public object objVal;

    [Rva(0x6a8b1d0)] public ValueBundle(object value) : this() { intVal=0;floatVal=0;strVal=null;objVal=value; }
    [Rva(0x52e660)] public override string ToString() { return strVal; }
    [Rva(0x6a8b2a0)] public static implicit operator ValueBundle(bool value) { return new ValueBundle{intVal=value?1L:0L}; }
    [Rva(0x192b350)] public static implicit operator bool(ValueBundle val) { return val.intVal!=0; }
    [Rva(0x6a8b2c0)] public static implicit operator ValueBundle(long val) { return new ValueBundle{intVal=val}; }
    [Rva(0x706310)] public static implicit operator long(ValueBundle val) { return val.intVal; }
    [Rva(0x6a8b2e0)] public static implicit operator ValueBundle(double val) { return new ValueBundle{floatVal=val}; }
    [Rva(0x2b473c0)] public static implicit operator double(ValueBundle val) { return val.floatVal; }
    [Rva(0x6a8b270)] public static implicit operator ValueBundle(string val) { return new ValueBundle{strVal=val}; }
    [Rva(0x52e660)] public static implicit operator string(ValueBundle val) { return val.strVal; }
    [Rva(0x6a8af30)] public bool Equals(ValueBundle other) { return intVal==other.intVal && floatVal==other.floatVal && strVal==other.strVal && ReferenceEquals(objVal,other.objVal); }
    [Rva(0x6a8af90)] public override bool Equals(object obj) { return obj is ValueBundle other && Equals(other); }
    [Rva(0x6a8b090)] public override int GetHashCode() { unchecked{int hash=17*23+intVal.GetHashCode();hash=hash*23+floatVal.GetHashCode();hash=hash*23+(strVal==null?0:strVal.GetHashCode());return hash*23+(objVal==null?0:objVal.GetHashCode());} }
    [Rva(0x6a8b210)] public static bool operator ==(ValueBundle a, ValueBundle b) { return a.Equals(b); }
    [Rva(0x6a8b300)] public static bool operator !=(ValueBundle a, ValueBundle b) { return !(a==b); }
    static ValueBundle() { } // .cctor 0x527f60: static data is imported from original memory
}
