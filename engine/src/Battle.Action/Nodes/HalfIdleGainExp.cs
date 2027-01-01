using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleGainExp : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _targetType;
        public TargetOptions _gainExpTargetOptions;
        public BuffData _upgradedBuff;

        public override SourceType allowedSource
        {
            [Rva(0x118cd10)] get { return SourceType.ALL; }
        }
        [Rva(0x118bf60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118bf60); }
        [Rva(0x118cad0)] public bool _TryGetCandidate(Character character, out Character candidate) { throw new NoImpl(0x118cad0); }
        [Rva(0x118c980)] public void _AddBuffToUpgradedCharacter(List<Character> characters, Blackboard blackboard) { throw new NoImpl(0x118c980); }
        [Rva(0x118c8c0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x118c8c0); }
        [Rva(0x118cca0)] public HalfIdleGainExp() { throw new NoImpl(0x118cca0); }
    }
}
