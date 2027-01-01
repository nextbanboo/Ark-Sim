using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.DB;

public partial interface IConverter
{
    void Serialize(object obj, System.IO.Stream stream);
    T Deserialize<T>(ConverterInput value);
    T Deserialize<T>(System.IO.Stream stream);
    object Deserialize(ConverterInput value);
    object Deserialize(System.IO.Stream stream);
    void Populate(TextAsset value, object target);
    void Populate(System.IO.Stream stream, object target);
    void SerializeBytes(byte[] bytes, System.IO.Stream stream);
    byte[] DeserializeBytes(System.IO.Stream stream);
    bool PreprocessText(TextAsset textAsset, System.IO.Stream outStream, ITableDataType table);
}
