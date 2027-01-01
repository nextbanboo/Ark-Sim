using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class LongHashSet : NumberHashSet<long>
{
    [Rva(0x6a85e90)] public LongHashSet() { // Native only delegates to NumberHashSet<long>'s default constructor.
 }
}
