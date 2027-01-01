using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CharPatchDB : Torappu.DB.ConstTable<CharPatchData, CharPatchDB>
{
    [Rva(0x2054430)] public CharPatchDB() { throw new NoImpl(0x2054430); }
}
