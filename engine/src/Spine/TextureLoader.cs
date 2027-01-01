using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial interface TextureLoader
{
    void Load(AtlasPage page, string path);
    void Unload(object texture);
}
