using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEffectKeyBySkinId : ActionNode
    {
        public string _skinIdKey;
        public string _originEffect;
        public string _toWriteKey;

        public override SourceType allowedSource
        {
            [Rva(0x1155130)] get { return SourceType.ALL; }
        }
        [Rva(0x1154f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var skin=blackboard.GetStringOrDefault(_skinIdKey,_skinIdKey,false);var origin=blackboard.GetStringOrDefault(_originEffect,_originEffect,false);if(!string.IsNullOrEmpty(skin) && !string.IsNullOrEmpty(_toWriteKey) && BattleController.hasInstance && BattleController.instance.skinHookerDataController.TryHookEffect(skin,origin,out var key))blackboard.Assign(_toWriteKey,key);return true; }
        [Rva(0x11550d0)] public AssignEffectKeyBySkinId() { throw new NoImpl(0x11550d0); }
    }
}
