using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessSwitchCharacter : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public bool _createBuffToTarget;
        public BuffData _buffToTarget;
        public bool _createBuffToSource;
        public BuffData _buffToSource;
        public string _targetWithBuff;
        public string _targetWithoutBuff;

        public override SourceType allowedSource
        {
            [Rva(0x10d7900)] get { return SourceType.ALL; }
        }
        [Rva(0x10d7680)] public bool _Validate(Character target, Character source) { throw new NoImpl(0x10d7680); }
        [Rva(0x10d6910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d6910); }
        [Rva(0x10d75c0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10d75c0); }
        [Rva(0x10d78a0)] public AutoChessSwitchCharacter() { throw new NoImpl(0x10d78a0); }
    }
}
