using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act44SideGainGrade : ActionNode
    {
        public const string TOUCH_CHARACTER_STR = "touch_character";
        public const string COLLIDE_ENEMY_STR = "collide_enemy";
        public const string ENEMY_FALLDOWN_STR = "enemy_falldown";
        public const string INTEGER_STR = "integer";
        public ActionTargetType _targetType;
        public bool _isAllyGainGrade;
        public bool _isEnemyGainGrade;
        public bool _isCollideGainGrade;
        public string _hitCountKey;
        public bool _isFallDownGainGrade;

        public override SourceType allowedSource
        {
            [Rva(0x10b4080)] get { return SourceType.ALL; }
        }
        [Rva(0x10b38f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b38f0); }
        [Rva(0x10b3ff0)] public Act44SideGainGrade() { throw new NoImpl(0x10b3ff0); }
    }
}
