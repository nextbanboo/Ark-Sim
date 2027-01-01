using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleAddNumericFactor : ActionNode
    {
        public string _key;
        public Torappu.Battle.GameMode.GameModeFactory.HalfIdleGameMode.NumericInfectFactor.AffectType _affectType;
        public Torappu.Battle.GameMode.GameModeFactory.HalfIdleGameMode.NumericInfectFactor.CalcType _calcType;
        public string _valueKey;
        public Torappu.Battle.GameMode.GameModeFactory.HalfIdleGameMode.NumericInfectFactor.ValidSourceType _validSource;

        public override SourceType allowedSource
        {
            [Rva(0x1189040)] get { return SourceType.ALL; }
        }
        [Rva(0x1188dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1188dd0); }
        [Rva(0x1188fb0)] public HalfIdleAddNumericFactor() { throw new NoImpl(0x1188fb0); }
    }
}
