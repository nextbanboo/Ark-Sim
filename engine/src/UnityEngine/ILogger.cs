using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial interface ILogger : ILogHandler
{
    ILogHandler logHandler { get; }
    bool logEnabled { get; }
    bool IsLogTypeAllowed(LogType logType);
    void Log(LogType logType, object message);
    void Log(LogType logType, object message, Object context);
    void LogError(string tag, object message);
    void LogFormat(LogType logType, string format, object[] args);
}
