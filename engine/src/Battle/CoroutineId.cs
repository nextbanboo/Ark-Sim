using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct CoroutineId
{
    public static CoroutineId NULL;
    public Coroutine coroutine;
    public CoroutineSimulator.InternalId simulatorId;

    public bool isValid
    {
        [Rva(0x691340)] get { return coroutine!=null || simulatorId.uid!=0; }
    }
    [Rva(0x691220)] public void MarkInvalid() { coroutine = null; simulatorId=CoroutineSimulator.InternalId.INVALID; }
    [Rva(0x6913b0)] public static explicit operator CoroutineId(Coroutine coroutine) { return new CoroutineId { coroutine = coroutine }; }
    [Rva(0x6913a0)] public static explicit operator CoroutineId(CoroutineSimulator.InternalId id) { throw new NoImpl(0x6913a0); }
    static CoroutineId() { } // .cctor 0x691290: static data is imported from original memory
}
