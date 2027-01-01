using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BuffDB : Torappu.DB.SimpleKVTable<BuffData, BuffDB>
{
    public Dictionary<string, BuffTemplate> m_buffTemplates;

    [Rva(0xb72740)] public bool TryGetTemplate(string templateKey, out BuffTemplate template) { throw new NoImpl(0xb72740); }
    [Rva(0xb72620)] public void LoadBuffTemplatesIfNot() { throw new NoImpl(0xb72620); }
    [Rva(0xb726e0)] public override void OnInit() { throw new NoImpl(0xb726e0); }
    [Rva(0xb728b0)] public BuffDB() { throw new NoImpl(0xb728b0); }
}
