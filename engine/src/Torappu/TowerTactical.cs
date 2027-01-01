using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TowerTactical
{
    public string pioneer;
    public string warrior;
    public string tank;
    public string sniper;
    public string caster;
    public string support;
    public string medic;
    public string special;

    [Rva(0x52acc0)] public TowerTactical() { }
}
