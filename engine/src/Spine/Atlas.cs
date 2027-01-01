using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Atlas : IEnumerable<AtlasRegion>, IEnumerable
{
    public List<AtlasPage> pages;
    public List<AtlasRegion> regions;
    public TextureLoader textureLoader;

    public List<AtlasRegion> Regions
    {
        [Rva(0x523c50)] get { return regions; }
    }
    public List<AtlasPage> Pages
    {
        [Rva(0x52e660)] get { return pages; }
    }
    [Rva(0x642e1d0)] public IEnumerator<AtlasRegion> GetEnumerator() { throw new NoImpl(0x642e1d0); }
    [Rva(0x642f090)] IEnumerator IEnumerable.GetEnumerator() { throw new NoImpl(0x642f090); }
    [Rva(0x642f110)] public Atlas(System.IO.TextReader reader, string dir, TextureLoader textureLoader) { throw new NoImpl(0x642f110); }
    [Rva(0x642f230)] public Atlas(List<AtlasPage> pages, List<AtlasRegion> regions) { throw new NoImpl(0x642f230); }
    [Rva(0x642e250)] public void Load(System.IO.TextReader reader, string imagesDir, TextureLoader textureLoader) { throw new NoImpl(0x642e250); }
    [Rva(0x642efa0)] public static string ReadValue(System.IO.TextReader reader) { throw new NoImpl(0x642efa0); }
    [Rva(0x642ede0)] public static int ReadTuple(System.IO.TextReader reader, string[] tuple) { throw new NoImpl(0x642ede0); }
    [Rva(0x642e110)] public void FlipV() { throw new NoImpl(0x642e110); }
    [Rva(0x642e050)] public AtlasRegion FindRegion(string name) { throw new NoImpl(0x642e050); }
    [Rva(0x642deb0)] public void Dispose() { throw new NoImpl(0x642deb0); }
    protected Atlas() { } // Placeholder: for subclasses and for loading snapshots
}
