using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Event
{
    public EventData data;
    public float time;
    public int intValue;
    public float floatValue;
    public string stringValue;
    public float volume;
    public float balance;

    public EventData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    public float Time
    {
        [Rva(0x76b780)] get { return time; }
    }
    public int Int
    {
        [Rva(0x52cd50)] get { return intValue; }
        [Rva(0x52d070)] set { intValue = value; }
    }
    public float Float
    {
        [Rva(0x9818b0)] get { return floatValue; }
        [Rva(0xb024f0)] set { floatValue = value; }
    }
    public string String
    {
        [Rva(0x5222c0)] get { return stringValue; }
        [Rva(0x525040)] set { stringValue = value; }
    }
    public float Volume
    {
        [Rva(0x5398d0)] get { return volume; }
        [Rva(0xb024e0)] set { volume = value; }
    }
    public float Balance
    {
        [Rva(0x18b7100)] get { return balance; }
        [Rva(0x18b75d0)] set { balance = value; }
    }
    [Rva(0x643a7b0)] public Event(float time, EventData data) { if (data == null) throw new ArgumentNullException("data", "data cannot be null."); this.time = time; this.data = data; }
    [Rva(0x3fcf850)] public override string ToString() { return data.Name; }
    protected Event() { } // Placeholder: for subclasses and for loading snapshots
}
