using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffect : ActionNode, IEffectSource
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public string _effectKey;
        public bool _useSourceFaceVactor;
        public bool _useSourceToTargetDirection;
        public bool _useConstDirection;
        public SharedConsts.Direction _constDirection;
        public bool _createEffectHoldBySource;
        public bool _createEffectConstDirectionHoldBySource;
        public bool _useAttackPlaybackSpeed;
        public bool _manualSetPlaybackSpeed;
        public string _blackboardKey;
        public float _playbackSpeed;

        public bool useSourceFaceVactor
        {
            [Rva(0x1110da0)] get { return _useSourceFaceVactor; }
        }
        public bool useSourceToTargetDirection
        {
            [Rva(0x1110e00)] get { return _useSourceToTargetDirection; }
        }
        public bool useConstDirection
        {
            [Rva(0x1110d40)] get { return _useConstDirection; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1110ce0)] get { return SourceType.ALL; }
        }
        [Rva(0x1110af0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1110af0); }
        [Rva(0x1110490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var target = GetActionTarget(ref snapshot, _targetType);
        if (target == null) return false;
        string key = string.IsNullOrEmpty(_effectKey) ? blackboard.GetStringOrDefault("effect", string.Empty, false) : _effectKey;
        key = TryHookEffect(ref snapshot, key);
        if (string.IsNullOrEmpty(key)) return false;
        var source = GetActionTarget(ref snapshot, _sourceType);
        float speed = 1f;
        if (_useAttackPlaybackSpeed)
        {
            if (target is Unit unit && unit.attack != null && unit.attack is AbilityStandard attack) speed = attack.playbackSpeed;
        }
        else if (_manualSetPlaybackSpeed)
            speed = string.IsNullOrEmpty(_blackboardKey) ? _playbackSpeed : blackboard.GetFloatOrDefault(_blackboardKey, _playbackSpeed, false);
        if (_useSourceFaceVactor && source != null)
            return BattleController.instance.CreateEffect(key, target, source, source.faceVector, speed) != null;
        if (_useSourceToTargetDirection && source != null)
            return BattleController.instance.CreateEffect(key, target, source, target.mapPosition - source.mapPosition, speed) != null;
        if (_createEffectConstDirectionHoldBySource && source != null)
            return BattleController.instance.CreateEffectHoldBySource(key, target, source, SharedConsts.FOUR_WAYS[(int)_constDirection], speed) != null;
        if (_createEffectHoldBySource && source != null)
            return BattleController.instance.CreateEffectHoldBySource(key, target, source, speed) != null;
        if (_useConstDirection) return BattleController.instance.CreateEffect(key, target, source, SharedConsts.FOUR_WAYS[(int)_constDirection], speed) != null;
        return BattleController.instance.CreateEffect(key, target, source, speed) != null;
    }
        [Rva(0x1110b90)] public virtual string TryHookEffect(ref Context.Snapshot snapshot, string originalEffect) { return originalEffect; }
        [Rva(0x1110c20)] public CreateEffect() { throw new NoImpl(0x1110c20); }
    }
}
