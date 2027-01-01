using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffUseOverrideBuffKey : CreateBuff
    {
        public string _overrideBuffKeyFormat;
        public BuffData m_data;

        public override BuffData data
        {
            [Rva(0x10fd8d0)] get { return m_data; }
        }
        [Rva(0x10fd670)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(m_data==null)m_data=_buff.DeepClone();m_data.buffKey=HGString.Format(_overrideBuffKeyFormat,snapshot.buff.key);return base.Execute(blackboard,sourceType,ref snapshot); }
        [Rva(0x10fd840)] public CreateBuffUseOverrideBuffKey() { throw new NoImpl(0x10fd840); }
    }
}
