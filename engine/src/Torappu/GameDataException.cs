using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public sealed partial class GameDataException : Exception
{
    [Rva(0x1ad9870)] public GameDataException(string message) { throw new NoImpl(0x1ad9870); }
    protected GameDataException() { } // Placeholder: for subclasses and for loading snapshots
}
