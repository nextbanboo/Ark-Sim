using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial interface AttachmentLoader
{
    RegionAttachment NewRegionAttachment(Skin skin, string name, string path);
    MeshAttachment NewMeshAttachment(Skin skin, string name, string path);
    BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string name);
    PathAttachment NewPathAttachment(Skin skin, string name);
    PointAttachment NewPointAttachment(Skin skin, string name);
    ClippingAttachment NewClippingAttachment(Skin skin, string name);
}
