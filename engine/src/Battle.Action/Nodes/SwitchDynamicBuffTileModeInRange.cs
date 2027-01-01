using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchDynamicBuffTileModeInRange : ActionNode, IEffectSource
    {
        public ActionTargetType _sourceType;
        public Operation _operation;
        public bool _requireCharacterNotOn;
        public int _modeIndex;
        public string _decBbKey;
        public string _rangeId;
        public string _effectKeyOnTile;
        public bool _useRangeRadius;
        public float _rangeRadius;
        public string _rangeRadiusKey;
        public bool _assignChangedCountToBb;
        public string _countBbKey;
        public string[] _checkTileKeys;

        public bool assignChangedCountToBb
        {
            [Rva(0x11eedc0)] get { return _assignChangedCountToBb; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11eed60)] get { return SourceType.ALL; }
        }
        [Rva(0x11eeba0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x11eeba0); }
        [Rva(0x11ee400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ee400); }
        [Rva(0x11eec40)] public SwitchDynamicBuffTileModeInRange() { throw new NoImpl(0x11eec40); }
        [Rva(0x52cd50)] public int _Execute_b__19_1(int modeIndex) { return _modeIndex; }

        public enum Operation
        {
            FLIP_BOOL = 0,
            INDEX = 1,
            DEC_INDEX = 2,
        }
    }
}
