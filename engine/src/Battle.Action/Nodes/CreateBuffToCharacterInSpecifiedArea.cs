using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffToCharacterInSpecifiedArea : ActionNode, IBuffSource
    {
        public bool _specifyByGridColumn;
        public BuffData _buffData;
        public bool _isDerivedBuff;
        public bool _ignoreTrap;
        public bool _ignoreToken;
        public bool _isExclude;
        public List<Tile> m_tileList;

        public override SourceType allowedSource
        {
            [Rva(0x1109630)] get { return SourceType.ALL; }
        }
        [Rva(0x1108fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1108fd0); }
        [Rva(0x11094d0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11094d0); }
        [Rva(0x1109570)] public CreateBuffToCharacterInSpecifiedArea() { throw new NoImpl(0x1109570); }
    }
}
