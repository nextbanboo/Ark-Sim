using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateBuffAllowAll : CreateBuff
    {
        public override SourceType allowedSource
        {
            [Rva(0x10f4a10)] get { return SourceType.ALL; }
        }
        [Rva(0x10f49b0)] public CreateBuffAllowAll() { throw new NoImpl(0x10f49b0); }
    }
}
