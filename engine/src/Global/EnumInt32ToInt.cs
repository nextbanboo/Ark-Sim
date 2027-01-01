using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EnumInt32ToInt
{
    public static int Convert<TEnum>(TEnum value) where TEnum : struct { throw new NoImpl(0x0); }
    public static TEnum RevertToEnum<TEnum>(int value) where TEnum : struct { throw new NoImpl(0x0); }
    protected EnumInt32ToInt() { } // 占位：给子类和读快照用
}
