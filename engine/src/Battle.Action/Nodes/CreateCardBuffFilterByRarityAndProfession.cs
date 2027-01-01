using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffFilterByRarityAndProfession : BaseCreateCardBuff
    {
        public RarityRankMask _rarity;
        public ProfessionCategory[] _profession;

        public ProfessionCategory professionGroup
        {
            [Rva(0x110d010)] get { throw new NoImpl(0x110d010); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x110cfb0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110cc70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110cc70); }
        [Rva(0x110cf10)] public CreateCardBuffFilterByRarityAndProfession() { throw new NoImpl(0x110cf10); }
    }
}
