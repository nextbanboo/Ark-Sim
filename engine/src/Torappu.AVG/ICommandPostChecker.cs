using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.AVG;

public partial interface ICommandPostChecker
{
    string cmdName { get; }
    void PostCheck(bool isTutorial, Command command);
    void OnCommandFinished(bool isTutorial, Command command);
    void OnStorySkipped(bool isTutorial);
}
