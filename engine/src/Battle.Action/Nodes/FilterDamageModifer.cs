using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterDamageModifer : ActionNode
    {
        public bool _filterAttackType;
        public Modifier.SourceAttackType _attackTypeFilter;
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _filterSharedMask;
        public Modifier.SharedFlagIndex _sharedFlag;
        public bool _filterModifierSource;
        public ActionTargetType _source;
        public bool _filterBySourceId;
        public string _sourceId;
        public bool _checkHasScource;
        public bool _isNoSource;
        public bool _filterModifierCancelled;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWay;

        public bool filterModifierSource
        {
            [Rva(0x1217770)] get { return _filterModifierSource; }
        }
        public bool filterModifierSourceAndFilterBySourceId
        {
            [Rva(0x1217700)] get { throw new NoImpl(0x1217700); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x12176a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1217210)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var m=snapshot.modifier;if(!m.isDamage || _filterModifierCancelled&&m.isCancelled)return false;if(_filterAttackType&&(m.attackType&_attackTypeFilter)!=_attackTypeFilter)return false;if(_filterApplyWay&&((m.applyWay&_applyWay)!=m.applyWay||m.applyWay==0))return false;if(_filterDamageType&&!Misc.IndexBelongToBinaryMask((int)m.damageType,(int)_damageMask)||_filterSharedMask&&!m.CheckSharedFlag(_sharedFlag))return false;if(_filterModifierSource){var s=snapshot.modifier.source;if(s==null)return false;if(_filterBySourceId){if(s.id!=_sourceId)return false;}else{var x=GetActionTarget(ref snapshot,_source);if(x==null||s==null||x!=s)return false;}}return !_checkHasScource||(m.source==null)==_isNoSource; }
        [Rva(0x1217630)] public FilterDamageModifer() { throw new NoImpl(0x1217630); }
    }
}
