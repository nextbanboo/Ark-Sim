using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3TaskData
{
    public string taskId;
    public string taskBaseDesc;
    public string taskDesc;
    public int taskLevel;
    public SandboxV3TaskDifficultyType difficulty;
    public SandboxV3TaskType taskType;
    public string taskTypeDesc;
    public string[] strParams;
    public int[] intParams;
    public int powerValue;
    public List<string> rewards;
    public int typeMask;
    public List<List<string>> checkRecipes;
    public string taskGroup;
    public List<string> preTaskGroupChain;

    [Rva(0x257a0a0)] public SandboxV3TaskData() { throw new NoImpl(0x257a0a0); }
}
