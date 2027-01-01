using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnsureBlackboardDefaultValue : ActionNode
    {
        public DefaultBlackboardSetting[] _defaultSettings;

        public override SourceType allowedSource
        {
            [Rva(0x10fec60)] get { return SourceType.ALL; }
        }
        [Rva(0x10feaa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(blackboard==null||_defaultSettings==null||_defaultSettings.Length==0)return false;foreach(var s in _defaultSettings){if(string.IsNullOrEmpty(s.key)||blackboard.ContainsKey(s.key)&&!s.overrideIfExists)continue;if(!string.IsNullOrEmpty(s.valStr))blackboard.Assign(s.key,s.valStr);else blackboard.Assign(s.key,s.val);}return true; }
        [Rva(0x10fec00)] public EnsureBlackboardDefaultValue() { throw new NoImpl(0x10fec00); }

        public partial class DefaultBlackboardSetting
        {
            public string key;
            public float val;
            public string valStr;
            public bool overrideIfExists;

            [Rva(0x52acc0)] public DefaultBlackboardSetting() { }
        }
    }
}
