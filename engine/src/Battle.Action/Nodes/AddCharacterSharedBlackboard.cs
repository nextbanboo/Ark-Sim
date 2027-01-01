using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddCharacterSharedBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public bool _isStringBB;
        public string _blackboardKey;
        public string _bbKeyFromBB;
        public float _value;
        public string _valueStr;
        public bool _isOverwrite;
        public bool _useValueKey;
        public string _valueKey;

        public bool useValueKey
        {
            [Rva(0x11516b0)] get { return _useValueKey; }
        }
        public bool isStringBB
        {
            [Rva(0x1151650)] get { return _isStringBB; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11515f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1151230)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var ch=GetActionTarget(ref snapshot,_target) as Character;if(ch==null)return false;var key=_blackboardKey;if(!string.IsNullOrEmpty(_bbKeyFromBB))blackboard.TryGetString(_bbKeyFromBB,out key);if(string.IsNullOrEmpty(key))return false;var bb=ch.sharedData.blackboard;if(_isStringBB){var v=_valueStr;if(_useValueKey&&!string.IsNullOrEmpty(_valueKey))v=blackboard.GetStringOrDefault(_valueKey,v,false);bb.Assign(key,v);}else{var v=_value;if(_useValueKey&&!string.IsNullOrEmpty(_valueKey))v=blackboard.GetFloatOrDefault(_valueKey,v,false);if(!_isOverwrite&&bb.TryGetFloat(key,out var old))v=old+v;bb.Assign(key,v);}return true; }
        [Rva(0x1151520)] public AddCharacterSharedBlackboard() { throw new NoImpl(0x1151520); }
    }
}
