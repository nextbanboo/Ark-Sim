using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshTokenDeployAndStackCnt : ActionNode
    {
        public bool _refreshTargetTokenOrHost;
        public string _maxDeployCntKey;
        public int _maxDeployCnt;
        public string _maxDeckStackCntKey;
        public int _maxDeckStackCnt;

        public override SourceType allowedSource
        {
            [Rva(0x1203660)] get { return SourceType.ALL; }
        }
        [Rva(0x1203440)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=snapshot.target as Character;if(c==null || string.IsNullOrEmpty(_maxDeployCntKey) || string.IsNullOrEmpty(_maxDeckStackCntKey))return false;int a=blackboard.GetIntOrDefault(_maxDeployCntKey,_maxDeployCnt,true),b=blackboard.GetIntOrDefault(_maxDeckStackCntKey,_maxDeckStackCnt,true);return c.RefreshTokenDeployAndStackCnt(_refreshTargetTokenOrHost,a,b); }
        [Rva(0x1203600)] public RefreshTokenDeployAndStackCnt() { throw new NoImpl(0x1203600); }
    }
}
