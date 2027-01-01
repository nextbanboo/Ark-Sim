using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ExtraBattleLogData
{
    public List<ExtraBattleLogDataKey> data;

    [Rva(0x1ad8610)] public ExtraBattleLogData() { throw new NoImpl(0x1ad8610); }
}
