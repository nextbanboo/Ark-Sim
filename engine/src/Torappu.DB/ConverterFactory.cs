using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public static partial class ConverterFactory
{
    [Rva(0x3ed7d10)] public static IConverter Create(ConverterType converterType) { throw new NoImpl(0x3ed7d10); }
    [Rva(0x3ed8220)] public static string GetTypeHash(ConverterType converterType, TypeMeta meta) { throw new NoImpl(0x3ed8220); }

    public enum ConverterType
    {
        JSON_DOT_NET = 0,
        BSON_DOT_NET = 1,
        CRYPTIC_A = 2,
        CRYPTIC_B = 3,
        CRYPTIC_WITH_SIGN = 4,
        BSON_CRYPTIC_WITH_SIGN = 5,
        BSON_WITH_SIGN = 6,
        FLAT_BUFFER = 7,
        UNITY_SERIALIZER_BSON = 8,
        UNITY_SERIALIZER_JSON = 9,
    }

    public partial struct TypeMeta
    {
        public Type dataType;

    }
}
