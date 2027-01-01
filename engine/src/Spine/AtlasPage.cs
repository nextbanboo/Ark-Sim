using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class AtlasPage
{
    public string name;
    public Format format;
    public TextureFilter minFilter;
    public TextureFilter magFilter;
    public TextureWrap uWrap;
    public TextureWrap vWrap;
    public object rendererObject;
    public int width;
    public int height;

    [Rva(0x642dd50)] public AtlasPage Clone() { throw new NoImpl(0x642dd50); }
    [Rva(0x52acc0)] public AtlasPage() { }
}
