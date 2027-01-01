using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffFilterByBuildableType : BaseCreateCardBuff
    {
        public BuildableType _buildableType;
        public bool _expectToken;

        public override SourceType allowedSource
        {
            [Rva(0x110c340)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110bff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110bff0); }
        [Rva(0x110c2a0)] public CreateCardBuffFilterByBuildableType() { throw new NoImpl(0x110c2a0); }
    }
}
