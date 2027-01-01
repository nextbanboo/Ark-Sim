using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffStackCntToBlackboard : ActionNode
    {
        public ActionTargetType _buffOwner;
        public bool _useSnapshotBuff;
        public string _buffKey;
        public bool _checkBuffCntSource;
        public ActionTargetType _buffCntSource;
        public bool _assignToSnapshot;
        public string _buffToAssignKey;
        public string _blackboardKey;

        public bool useSnapshotBuff
        {
            [Rva(0x11060d0)] get { return _useSnapshotBuff; }
        }
        public bool needAssignBuffKey
        {
            [Rva(0x1106070)] get { return _assignToSnapshot == false; }
        }
        public bool checkBuffCntSource
        {
            [Rva(0x1106000)] get { throw new NoImpl(0x1106000); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1105fa0)] get { return SourceType.ALL; }
        }
        [Rva(0x1105d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=GetActionTarget(ref snapshot,_buffOwner);var src=GetActionTarget(ref snapshot,_buffCntSource);if(b==null||(_checkBuffCntSource&&src==null)||(_useSnapshotBuff&&snapshot.buff==null)||string.IsNullOrEmpty(_blackboardKey))return false;int v=_useSnapshotBuff?snapshot.buff.stackCnt:_checkBuffCntSource?b.GetBuffStackCountFromCertainSource(_buffKey,src):b.GetBuffStackCount(_buffKey);if(!_assignToSnapshot){var buff=b.buffContainer.GetFirstBuffByKey(_buffToAssignKey);if(buff==null)return false;blackboard=buff.blackboard;}blackboard.Assign(_blackboardKey,v);return true; }
        [Rva(0x1105f00)] public AssignBuffStackCntToBlackboard() { throw new NoImpl(0x1105f00); }
    }
}
