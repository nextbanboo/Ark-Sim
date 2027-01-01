using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlySelectCard : ActionNode
    {
        public LegionCardLibraryType _cardType;
        public string _rangeNumKey;
        public string _canSelectNumKey;
        public string _goldNumWhenSellCard;
        public bool _discardUnselected;
        public bool _putInPendingIfHandFull;
        public LegionSelectCardType _selectCardType;
        public string[] _specificCardKeys;
        public ProfessionCategory[] _profession;

        public ProfessionCategory professionGroup
        {
            [Rva(0x11aac50)] get { throw new NoImpl(0x11aac50); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11aabf0)] get { return SourceType.ALL; }
        }
        [Rva(0x11aa7c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aa7c0); }
        [Rva(0x11aab10)] public LegionModeOnlySelectCard() { throw new NoImpl(0x11aab10); }
    }
}
