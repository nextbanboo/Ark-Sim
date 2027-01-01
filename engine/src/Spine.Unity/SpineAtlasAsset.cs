using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class SpineAtlasAsset : AtlasAssetBase
{
    public TextAsset atlasFile;
    public Material[] materials;
    public Atlas atlas;

    public override bool IsLoaded
    {
        [Rva(0x23647f0)] get { throw new NoImpl(0x23647f0); }
    }
    public override IEnumerable<Material> Materials
    {
        [Rva(0x523c40)] get { throw new NoImpl(0x523c40); }
    }
    public override int MaterialCount
    {
        [Rva(0x6478420)] get { throw new NoImpl(0x6478420); }
    }
    public override Material PrimaryMaterial
    {
        [Rva(0x72ac90)] get { throw new NoImpl(0x72ac90); }
    }
    [Rva(0x64773c0)] public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Material[] materials, bool initialize) { throw new NoImpl(0x64773c0); }
    [Rva(0x64774b0)] public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Texture2D[] textures, Material materialPropertySource, bool initialize) { throw new NoImpl(0x64774b0); }
    [Rva(0x64779d0)] public static SpineAtlasAsset CreateRuntimeInstance(TextAsset atlasText, Texture2D[] textures, Shader shader, bool initialize) { throw new NoImpl(0x64779d0); }
    [Rva(0x9508a0)] public void Reset() { throw new NoImpl(0x9508a0); }
    [Rva(0x13560c0)] public override void Clear() { throw new NoImpl(0x13560c0); }
    [Rva(0x6478040)] public override Atlas GetAtlas() { throw new NoImpl(0x6478040); }
    [Rva(0x6477ac0)] public Mesh GenerateMesh(string name, Mesh mesh, out Material material, float scale) { throw new NoImpl(0x6477ac0); }
    [Rva(0x536730)] public SpineAtlasAsset() { throw new NoImpl(0x536730); }
}
