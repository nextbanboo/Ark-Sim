using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerOpenServer
{
    public OpenServerChainLogin chainLogin;
    public OpenServerCheckIn checkIn;
    public OpenServerFullOpen fullOpen;

    [Rva(0x225c900)] public PlayerOpenServer() { throw new NoImpl(0x225c900); }
}
