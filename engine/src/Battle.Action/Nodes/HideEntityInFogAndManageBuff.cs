using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideEntityInFogAndManageBuff : ActionNode, IBuffSource, ICreateBuffNode
    {
        public BuffData _buff;
        public BuffData _buffToTrap;
        public BuffData _buffToNPC;
        public string _filterTag;
        public string _hideTrapFilterTag;
        public string _npcFilterTag;
        public string _enemyNotShowBuff;
        public bool _enemyShowInDialogState;
        public string _trapNotHideBuff;

        public override SourceType allowedSource
        {
            [Rva(0x11cc0e0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11cb590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cb590); }
        [Rva(0x11cbc50)] public bool HideUnit(Character unit, bool hide, ref Context.Snapshot snapshot, Blackboard blackboard) { throw new NoImpl(0x11cbc50); }
        [Rva(0x11cba60)] public bool HideUnit(Enemy unit, bool hide, ref Context.Snapshot snapshot, Blackboard blackboard) { throw new NoImpl(0x11cba60); }
        [Rva(0x11cb9b0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11cb9b0); }
        [Rva(0x11cc050)] public HideEntityInFogAndManageBuff() { throw new NoImpl(0x11cc050); }
    }
}
