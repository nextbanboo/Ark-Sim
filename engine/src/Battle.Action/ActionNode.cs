using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public abstract partial class ActionNode
{
    public abstract SourceType allowedSource { get; }
    public virtual ExecuteCondition executeCondition
    {
        [Rva(0x1095430)] get { return ExecuteCondition.PREVIOUS_SUCCEED; }
    }
    public abstract bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot);
    [Rva(0x1095330)] public override string ToString() { throw new NoImpl(0x1095330); }
    [Rva(0x10953d0)] public ActionNode() { }

    public enum SourceType
    {
        NONE = 0,
        FROM_BUFF = 1,
        FROM_ABILITY = 2,
        FROM_PROJECTILE = 4,
        FROM_BATTLE_AVG = 8,
        FROM_ENVIRONMENT = 16,
        FROM_VALIDATOR = 32,
        ALL = 63,
    }

    public enum ExecuteCondition
    {
        ALWAYS = 0,
        PREVIOUS_SUCCEED = 1,
        PREVIOUS_FAILED = 2,
    }
}
