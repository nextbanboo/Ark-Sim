using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyDrawCardViaProfession : ActionNode
    {
        public List<ProfessionCategory> _professions;
        public bool _randomDrawCard;
        public bool _addCardBuff;
        public bool _drawCardFromUsedAndPending;
        public ProfessionCategory m_targetProfessionGroup;

        public override SourceType allowedSource
        {
            [Rva(0x11a6620)] get { return SourceType.ALL; }
        }
        [Rva(0x11a6200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a6200); }
        [Rva(0x11a6560)] public LegionModeOnlyDrawCardViaProfession() { throw new NoImpl(0x11a6560); }
    }
}
