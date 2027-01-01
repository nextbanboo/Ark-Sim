using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public static partial class FlatBufferUniversalSerializer
{
    public static Google.FlatBuffers.FlatBufferBuilder s_builder;

    public static T Deserialize<T>(byte[] bytes) { throw new NoImpl(0x0); }
    static FlatBufferUniversalSerializer() { } // .cctor 0x3edc4e0: static data is imported from original memory
}
