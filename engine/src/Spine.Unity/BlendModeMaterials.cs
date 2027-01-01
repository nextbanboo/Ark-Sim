using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class BlendModeMaterials
{
    public bool requiresBlendModeMaterials;
    public bool applyAdditiveMaterial;
    public List<ReplacementMaterial> additiveMaterials;
    public List<ReplacementMaterial> multiplyMaterials;
    public List<ReplacementMaterial> screenMaterials;

    public bool RequiresBlendModeMaterials
    {
        [Rva(0x5244c0)] get { return requiresBlendModeMaterials; }
        [Rva(0x5245a0)] set { throw new NoImpl(0x5245a0); }
    }
    [Rva(0x64618d0)] public void ApplyMaterials(SkeletonData skeletonData) { throw new NoImpl(0x64618d0); }
    [Rva(0x6461d60)] public AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, List<ReplacementMaterial> replacementMaterials) { throw new NoImpl(0x6461d60); }
    [Rva(0x6461f30)] public BlendModeMaterials() { throw new NoImpl(0x6461f30); }

    public partial class ReplacementMaterial
    {
        public string pageName;
        public Material material;

        [Rva(0x52acc0)] public ReplacementMaterial() { }
    }
}
