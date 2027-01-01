using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DywqgsCheckChessSiege : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public TargetOptions _targetOptions;
        public TileSelector.Options _options;
        public BuffData _flagBuff;
        public List<BuffData> _buffs;
        public string _siegedAudioSignal;
        public const string SURROUND_RANGE_ID = "x-5";

        public override SourceType allowedSource
        {
            [Rva(0x126efe0)] get { return SourceType.ALL; }
        }
        [Rva(0x126e170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126e170); }
        [Rva(0x126eb20)] public void _SearchSurroundCharSiegeState(Character character, Character lastCharacter, ref int liveCnt, List<Character> checkChars) { throw new NoImpl(0x126eb20); }
        [Rva(0x126ea60)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x126ea60); }
        [Rva(0x126ef70)] public DywqgsCheckChessSiege() { throw new NoImpl(0x126ef70); }
    }
}
