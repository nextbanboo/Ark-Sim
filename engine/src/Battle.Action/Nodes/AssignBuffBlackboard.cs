using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _valueKey;
        public string _buffKey;
        public bool _useBlackboardBuffKey;
        public string _buffKeyAssignFrom;
        public bool _useCurBuffBB;
        public bool _assignString;
        public float _defaultValue;
        public bool _assignFirstBuff;
        public bool _checkAssignToBuffSource;
        public ActionTargetType _assignToBuffSourceType;
        public AssignMode _assignMode;
        public bool _assignToMainBuff;
        public bool _includeDisableBuffs;

        public bool checkAssignToBuffSource
        {
            [Rva(0x10df550)] get { return _checkAssignToBuffSource; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10df190)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10df1f0)] get { throw new NoImpl(0x10df1f0); }
        }
        [Rva(0x10de920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);var s=GetActionTarget(ref snapshot,_assignToBuffSourceType);if(x==null||string.IsNullOrEmpty(_blackboardKey)||_checkAssignToBuffSource&&s==null)return false;var k=_useBlackboardBuffKey?blackboard.GetStringOrDefault("buff_key",_buffKey,true):_buffKey;if(string.IsNullOrEmpty(k)&&!_useCurBuffBB&&!_assignToMainBuff)return false;var b=blackboard;if(!string.IsNullOrEmpty(_buffKeyAssignFrom)){var src=x.buffContainer.GetFirstBuffByKey(_buffKeyAssignFrom);if(src==null)return false;b=src.blackboard;}if(_assignToMainBuff){if(snapshot.mainBuff==null)return false;_AssignBuffBlackboard(b,snapshot.mainBuff);}if(_useCurBuffBB){_AssignBlackboard(b,blackboard);return true;}if(_assignFirstBuff)return _AssignBuffBlackboard(b,_checkAssignToBuffSource?x.buffContainer.GetFirstBuffByKeyAndSource(k,s):x.buffContainer.GetFirstBuffByKey(k));using var pooled=ObjectPoolUtils.GetList<Buff>(out var ls);if(_checkAssignToBuffSource){if(_includeDisableBuffs)x.buffContainer.GetAllUnfinishedBuffsByKeyAndSource(k,s,ls);else x.buffContainer.GetAllBuffsByKeyAndSource(k,s,ls);}else{if(_includeDisableBuffs)x.buffContainer.GetAllUnfinishedBuffsByKey(k,ls);else x.buffContainer.GetAllBuffsByKey(k,ls);}if(ls.Count==0)return false;foreach(var it in ls)if(!_AssignBuffBlackboard(b,it))return false;return true; }
        [Rva(0x10df070)] public bool _AssignBuffBlackboard(Blackboard assignFromBlackboard, Buff buff) { return buff!=null&&_AssignBlackboard(assignFromBlackboard,buff.blackboard); }
        [Rva(0x10deeb0)] public bool _AssignBlackboard(Blackboard assignFromBlackboard, Blackboard assignToBlackboard) { if(_assignString)assignToBlackboard.Assign(_blackboardKey,assignFromBlackboard.GetStringOrDefault(_valueKey,string.Empty,false));else{var v=assignFromBlackboard.GetFloatOrDefault(_valueKey,_defaultValue,false);if(_assignMode!=AssignMode.OVERRIDE&&assignToBlackboard.TryGetFloat(_blackboardKey,out var b))v=_assignMode==AssignMode.MAX?MathUtil.Max(v,b):MathUtil.Min(v,b);assignToBlackboard.Assign(_blackboardKey,v);}return true; }
        [Rva(0x10df130)] public AssignBuffBlackboard() { throw new NoImpl(0x10df130); }

        public enum AssignMode
        {
            OVERRIDE = 0,
            MIN = 1,
            MAX = 2,
        }
    }
}
