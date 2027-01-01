using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EnvActionToUnit : GlobalEnvSystem.EnvEventExecutor
{
    public List<string> _envStatus;
    public TargetOptions _options;
    public ActionArray _actions;

    [Rva(0x782450)] public override void Init(GlobalEnvSystem owner) { throw new NoImpl(0x782450); }
    [Rva(0x782550)] public override void OnEnvChanged(string status, Entity target, Entity sourceNullable) { base.OnEnvChanged(status, target, sourceNullable); if (_envStatus != null && _envStatus.Count > 0 && !_envStatus.Contains(status)) return; RunActionsOnTarget(target, sourceNullable); }
    [Rva(0x782650)] public void RunActionsOnTarget(Entity entity, Entity sourceNullable) { if (!_options.VerifyTarget(entity, false)) return; var guard = context.BeginChangeGard(); try { guard.target = entity; guard.source = sourceNullable; Torappu.Battle.Action.ActionUtil.RunActions(_actions.Value, (Torappu.Battle.Action.ActionNode.SourceType)0x10, blackboard); } finally { guard.Dispose(); } }
    [Rva(0x7823b0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x7823b0); }
    [Rva(0x7827d0)] public EnvActionToUnit() { throw new NoImpl(0x7827d0); }
}
