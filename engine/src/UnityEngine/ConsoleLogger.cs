using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class ConsoleLogger : Hypergryph.Log.ILogger
{
    public Hypergryph.Log.LogBuilder m_logBuilder;

    [Rva(0x596fb0)] [Visual] public ConsoleLogger(Hypergryph.Log.LogBuilder logBuilder) { }
    [Rva(0x5e05690)] [Visual] public void Log(ref Hypergryph.Log.LogMessage msg) { }
    [Rva(0x5e05580)] [Visual] public static void LogToUnity(Hypergryph.Log.LogLevel level, string msg, Exception exception, Object context) { }
    protected ConsoleLogger() { } // Placeholder: for subclasses and for loading snapshots
}
