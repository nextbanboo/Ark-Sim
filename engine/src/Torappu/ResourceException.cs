using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public sealed partial class ResourceException : Exception
{
    [Rva(0x1adb240)] public ResourceException(string resource, string message) { throw new NoImpl(0x1adb240); }
    protected ResourceException() { } // Placeholder: for subclasses and for loading snapshots
}
