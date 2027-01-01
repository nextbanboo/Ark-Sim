using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffByCurRespawningTime : BaseCreateCardBuff
    {
        public ActionTargetType _sourceType;
        public ProfessionCategory _profession;
        public bool _isMin;

        public override SourceType allowedSource
        {
            [Rva(0x110b600)] get { return SourceType.ALL; }
        }
        [Rva(0x110b150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110b150); }
        [Rva(0x110b550)] public CreateCardBuffByCurRespawningTime() { throw new NoImpl(0x110b550); }
    }
}
