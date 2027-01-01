using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial interface ILogHandler
{
    void LogFormat(LogType logType, Object context, string format, object[] args);
    void LogException(Exception exception, Object context);
}
