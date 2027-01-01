using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleEntityData
{
    public string id;
    public string alias;
    public string tmplId;
    public string nameCn;
    public string nameEn;
    public AttributesData attributes;

    [Rva(0x52e660)] public override string ToString() { return id; }
    [Rva(0xb5a280)] public BattleEntityData() { throw new NoImpl(0xb5a280); }
}
