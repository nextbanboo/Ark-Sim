using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemySpecialBlockCondition : ActionNode
    {
        public ActionTargetType _enemy;
        public Enemy.SpecialBlockCondition.Type _type;
        public List<Enemy.SpecialBlockCondition.BuffKeyPair> _buffKeyPairs;
        public string[] _filterTags;

        public override SourceType allowedSource
        {
            [Rva(0x127bf10)] get { return SourceType.ALL; }
        }
        public bool filterBuffKeyPairs
        {
            [Rva(0x127bf70)] get { throw new NoImpl(0x127bf70); }
        }
        public bool filterTags
        {
            [Rva(0x127bfe0)] get { return _type == Enemy.SpecialBlockCondition.Type.FILTER_TAGS; }
        }
        [Rva(0x127bd10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127bd10); }
        [Rva(0x127bea0)] public SetEnemySpecialBlockCondition() { throw new NoImpl(0x127bea0); }
    }
}
