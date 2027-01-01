using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerGiftProgressData
{
    public PlayerGiftProgressPerData oneTime;
    public PlayerGiftProgressPerData level;
    public PlayerGiftProgressPerData weekly;
    public PlayerGiftProgressPerData monthly;
    public PlayerGiftProgressPerData choose;
    public PlayerGiftProgressPerData conditionChoose;

    [Rva(0x225ad40)] public PlayerGiftProgressData() { throw new NoImpl(0x225ad40); }
}
