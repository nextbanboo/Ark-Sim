using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BuffTemplateDB : Torappu.DB.SimpleKVTable<BuffTemplateDBData, BuffTemplateDB>
{
    [Rva(0xb72920)] public BuffTemplateDB() { throw new NoImpl(0xb72920); }
}
