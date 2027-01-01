using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityResolveScoreMultiplierScale : ActionNode
    {
        public string _buffKey;
        public string _scaleKey;
        public string _enemyTalentAbilityName;
        public string _enemyTalentScaleKey;
        public string[] _envKey;
        public string _envScaleKey;
        public string _outputKey;
        public float _defaultScale;
        public bool _tryRuntimeLoadEnv;

        public override SourceType allowedSource
        {
            [Rva(0x1188550)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1187b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1187b80); }
        [Rva(0x1187df0)] public float _ResolveScale(Blackboard blackboard, Buff originalBuff, Context.Snapshot snapshot) { throw new NoImpl(0x1187df0); }
        [Rva(0x1188310)] public bool _TryGetScaleFromBlackboard(Blackboard targetBlackboard, out float scale) { throw new NoImpl(0x1188310); }
        [Rva(0x11881d0)] public bool _TryGetEnemyTalentScale(Enemy enemy, out float scale) { throw new NoImpl(0x11881d0); }
        [Rva(0x1188410)] public GameCityResolveScoreMultiplierScale() { throw new NoImpl(0x1188410); }
    }
}
