using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FileLogger : IDisposable
{
    public Options m_options;
    public System.IO.StreamWriter m_streamWriter;

    public string path { get; set; }
    [Rva(0x1e3f760)] public FileLogger(Options options, string nameFormat) { throw new NoImpl(0x1e3f760); }
    [Rva(0x1e3f340)] public void Dispose() { throw new NoImpl(0x1e3f340); }
    [Rva(0x1e3f4b0)] public void Log(LogLevel level, string message) { throw new NoImpl(0x1e3f4b0); }
    [Rva(0x1e3f2d0)] public bool CheckLogLevel(LogLevel level) { throw new NoImpl(0x1e3f2d0); }
    [Rva(0x1e3f680)] public void _OnCatchLog(string logString, string stackTrace, LogType type) { throw new NoImpl(0x1e3f680); }
    [Rva(0x1e3f570)] public string _GenFilePath(string format) { throw new NoImpl(0x1e3f570); }
    [Rva(0x1e3f410)] public static string GetLogDirPath(string dir) { throw new NoImpl(0x1e3f410); }
    protected FileLogger() { } // Placeholder: for subclasses and for loading snapshots

    public enum LogLevel
    {
        DEBUG = 0,
        INFO = 1,
        WARN = 2,
        ERROR = 3,
        FATAL = 4,
    }

    public partial struct Options
    {
        public LogLevel logLevel;
        public bool receiveUnityLog;
        public bool autoFlush;

    }
}
