using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3AnimalSave
{
    public string animalId;
    public GridPosition gridPosition;
    public FP hpRatio;
    public FP sp;

    [Rva(0x52acc0)] public SandboxV3AnimalSave() { }
}
