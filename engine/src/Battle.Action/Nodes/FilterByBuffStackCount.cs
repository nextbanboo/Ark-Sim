using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByBuffStackCount : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public int _stackCount;
        public string _stackCountKey;
        public int _stackCountPeeling;
        public CompareType _condType;
        public bool _checkFromUnoverridableBuffCount;
        public bool _checkSnapshotBuff;
        public bool _checkBuffSource;
        public ActionTargetType _sourceType;
        public bool _checkTargetHost;

        public bool checkBuffSource
        {
            [Rva(0x1216110)] get { return _checkBuffSource; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x12160b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1215d20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null)return false;if(_checkTargetHost){var u=x as Unit;if(u==null)return false;x=u.FetchHost();if(x==null)return false;}var s=GetActionTarget(ref snapshot,_sourceType);if(_checkBuffSource&&s==null)return false;if(_checkSnapshotBuff?snapshot.buff==null:string.IsNullOrEmpty(_buffKey))return false;int n=_stackCount;if(!string.IsNullOrEmpty(_stackCountKey))n=blackboard.GetIntOrDefault(_stackCountKey,0,false);int off=_stackCountPeeling;var cmp=MathUtil.GetCompareFuncFP(_condType);int count;if(_checkFromUnoverridableBuffCount)count=_checkBuffSource?x.GetBuffCountByKeyFromAllBuffsWithCertainSource(_buffKey,s):x.GetBuffCountByKeyFromAllBuffs(_buffKey);else if(_checkSnapshotBuff)count=snapshot.buff.stackCnt;else count=_checkBuffSource?x.GetBuffStackCountFromCertainSource(_buffKey,s):x.GetBuffStackCount(_buffKey);return cmp((FP)count,(FP)(n+off)); }
        [Rva(0x1216040)] public FilterByBuffStackCount() { throw new NoImpl(0x1216040); }
    }
}
