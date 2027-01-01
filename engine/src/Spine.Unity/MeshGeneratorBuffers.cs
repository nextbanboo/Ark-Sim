using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial struct MeshGeneratorBuffers
{
    public int vertexCount;
    public Vector3[] vertexBuffer;
    public Vector2[] uvBuffer;
    public Color32[] colorBuffer;
    public MeshGenerator meshGenerator;

}
