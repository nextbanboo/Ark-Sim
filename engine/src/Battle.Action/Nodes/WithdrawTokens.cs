using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class WithdrawTokens : ActionNode
    {
        public bool _switchToDeadState;
        public bool _force;
        public bool _checkContainsBuff;
        public string _buffKey;
        public bool _needLog;

        public override SourceType allowedSource
        {
            [Rva(0x12073b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1206f90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var host = snapshot.target as Character;
            if (host == null || (_checkContainsBuff && string.IsNullOrEmpty(_buffKey))) return false;
            using var tokens = BattleController.AllocateEntityList_DISPOSE();
            host.FetchTokenOrHost(128, tokens, null);
            for (int i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i] as Character;
                if (token != null && (!_checkContainsBuff || token.ContainsBuff(_buffKey)))
                    token.Withdraw(_switchToDeadState, _force, false, _needLog);
            }
            return tokens.Count > 0;
        }
        [Rva(0x1207320)] public WithdrawTokens() { throw new NoImpl(0x1207320); }
    }
}
