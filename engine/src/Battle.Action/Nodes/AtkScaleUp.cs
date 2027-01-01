using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AtkScaleUp : ActionNode
    {
        public bool _filterApplyWay;
        public string _filterProjectileKey;
        public SourceApplyWay _applyWay;
        public float _defaultValue;
        public bool _filterNoneApplyWay;
        public bool _cancelIfAtkScaleZero;
        public string _atkScaleKey;
        public bool _overwriteAtkScale;

        public override SourceType allowedSource
        {
            [Rva(0x1155510)] get { return SourceType.ALL; }
        }
        [Rva(0x1155190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_atkScaleKey))return false;var x=snapshot.target;if(_filterApplyWay){if(x==null)return false;if(_filterNoneApplyWay){if(x.allApplyWay!=0)return false;}else if((_applyWay & x.allApplyWay)!=_applyWay)return false;}if(!string.IsNullOrEmpty(_filterProjectileKey) && (snapshot.projectile==null||!string.Equals(snapshot.projectile.key,_filterProjectileKey)))return false;if(_cancelIfAtkScaleZero && snapshot.atkInfo.atkScale==FP.Zero)return false;var a=snapshot.atkInfo.atkScale;var v=blackboard.GetFpOrDefault(_atkScaleKey,(FP)_defaultValue,true);snapshot.atkInfo.atkScale=_overwriteAtkScale?v:BattleUtil.MergeScale(a,v);return true; }
        [Rva(0x1155450)] public AtkScaleUp() { throw new NoImpl(0x1155450); }
    }
}
