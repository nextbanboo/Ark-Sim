using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class KillTokens : ActionNode
    {
        public bool _checkContainsBuff;
        public string _buffKey;
        public bool _checkModes;
        public List<int> _modes;
        public bool _snapshotSourceAsTarget;

        public bool checkContainsBuff
        {
            [Rva(0x1201c50)] get { return _checkContainsBuff; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1201bf0)] get { return SourceType.ALL; }
        }
        [Rva(0x12016e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var host = (_snapshotSourceAsTarget ? snapshot.source : snapshot.target) as Character;
        if (host == null || (_checkContainsBuff && string.IsNullOrEmpty(_buffKey))) return false;
        using var tokens = BattleController.AllocateEntityList_DISPOSE();
        host.FetchTokenOrHost(128, tokens, null);
        for (int i = 0; i < tokens.Count; i++)
        {
            if (_checkContainsBuff && !tokens[i].ContainsBuff(_buffKey)) continue;
            if (_checkModes && tokens[i] is Unit unit && !_modes.Contains(unit.currentModeIndex)) continue;
            tokens[i].Suicide(false, true);
        }
        return tokens.Count > 0;
    }
        [Rva(0x1201b10)] public KillTokens() { throw new NoImpl(0x1201b10); }
    }
}
