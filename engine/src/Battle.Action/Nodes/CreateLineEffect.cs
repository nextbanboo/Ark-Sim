using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateLineEffect : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public string _effectKey;
        public bool _useSourceFaceVactor;
        public bool _useAttackPlaybackSpeed;
        public bool _useHostAsTarget;
        public bool _useTargetAsEffectSource;

        public override SourceType allowedSource
        {
            [Rva(0x115be40)] get { return SourceType.ALL; }
        }
        [Rva(0x115bd10)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x115bd10); }
        [Rva(0x115b840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var target = GetActionTarget(ref snapshot, _targetType);
        if (target == null) return false;
        string key = string.IsNullOrEmpty(_effectKey) ? blackboard.GetStringOrDefault("effect", string.Empty, false) : _effectKey;
        if (string.IsNullOrEmpty(key)) return false;
        var start = GetActionTarget(ref snapshot, _sourceType);
        var source = _useTargetAsEffectSource ? target : start;
        if (_useHostAsTarget)
        {
            if (start is not Unit host) return false;
            target = host.FetchHost();
            if (target == null) return false;
        }
        float speed = 1f;
        if (_useAttackPlaybackSpeed)
        {
            if (target is Unit unit && unit.attack != null && unit.attack is AbilityStandard attack) speed = attack.playbackSpeed;
        }
        var fx = _useSourceFaceVactor && start != null
            ? BattleController.instance.CreateEffect(key, target, source, start.faceVector, speed)
            : BattleController.instance.CreateEffect(key, target, source, speed);
        if (fx == null) return false;
        var emitter = fx.GetComponentInChildren<Effects.LineEffectEmitterDynamic>();
        if (emitter == null) return false;
        emitter.startPointOwner = start;
        emitter.endPointOwner = target;
        return true;
    }
        [Rva(0x115bdb0)] public CreateLineEffect() { throw new NoImpl(0x115bdb0); }
    }
}
