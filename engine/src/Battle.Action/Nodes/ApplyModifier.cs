using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyModifier : ActionNode
    {
        public Modifier m_modifier;

        public Modifier modifier
        {
            [Rva(0x11af230)] get { return m_modifier; }
            [Rva(0x11af350)] set { m_modifier=value; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11af1d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11aef50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.target!=null&&snapshot.source!=null&&snapshot.target.ApplyModifier(ref m_modifier,false); }
        [Rva(0x11af170)] public ApplyModifier() {  }
        [Rva(0x11af060)] public ApplyModifier(ref Modifier modifier) { throw new NoImpl(0x11af060); }
    }
}
