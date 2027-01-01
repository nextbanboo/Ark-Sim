using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfo : ActionNode
    {
        public LogType _logType;
        public string _key;
        public bool _loadKeyFromBlackBoard;
        public bool _countInHostIfToken;
        public int _additionValue;
        public string _additionValueKey;
        public LogAttributeType _attributeType;
        public ActionTargetType _target;

        public bool InspectKey
        {
            [Rva(0x10db280)] get { throw new NoImpl(0x10db280); }
        }
        public bool InspectAttributeType
        {
            [Rva(0x10db220)] get { return _logType == Nodes.LogExtraBattleInfo.LogType.ATTRIBUTE; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10db2f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10da1f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var to=Nodes.GetActionTarget(ref snapshot,_target);if(to==null)return false;if(_logType==LogType.CHARACTER_SKILL&&(snapshot.source as Character)?.skill==null)return false;if((_logType==LogType.HIDDEN_WAVE_START||_logType==LogType.HIDDEN_WAVE_END)&&!(to is Enemy))return false;return BattleController.instance.logger!=null; }
        [Rva(0x10db180)] public LogExtraBattleInfo() { throw new NoImpl(0x10db180); }

        public enum LogType
        {
            NONE = 0,
            SIMPLE = 1,
            DETAILED = 2,
            ATTRIBUTE = 3,
            CHARACTER_SKILL = 4,
            HIDDEN_WAVE_START = 5,
            HIDDEN_WAVE_END = 6,
            PLAY_TIME = 7,
            RUNE = 8,
        }

        public enum LogAttributeType
        {
            NONE = 0,
            HP_RATIO = 1,
            SP = 2,
            COST = 3,
        }
    }
}
