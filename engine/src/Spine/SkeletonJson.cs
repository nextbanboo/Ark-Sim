using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class SkeletonJson
{
    public AttachmentLoader attachmentLoader;
    public List<LinkedMesh> linkedMeshes;

    public float Scale { get; set; }
    [Rva(0x645b630)] public SkeletonJson(Atlas[] atlasArray) { throw new NoImpl(0x645b630); }
    [Rva(0x645b520)] public SkeletonJson(AttachmentLoader attachmentLoader) { throw new NoImpl(0x645b520); }
    [Rva(0x6457090)] public SkeletonData ReadSkeletonData(string path) { throw new NoImpl(0x6457090); }
    [Rva(0x6457230)] public SkeletonData ReadSkeletonData(System.IO.TextReader reader) { throw new NoImpl(0x6457230); }
    [Rva(0x6455f10)] public Attachment ReadAttachment(Dictionary<string, object> map, Skin skin, int slotIndex, string name, SkeletonData skeletonData) { throw new NoImpl(0x6455f10); }
    [Rva(0x645b0e0)] public void ReadVertices(Dictionary<string, object> map, VertexAttachment attachment, int verticesLength) { throw new NoImpl(0x645b0e0); }
    [Rva(0x64516e0)] public void ReadAnimation(Dictionary<string, object> map, string name, SkeletonData skeletonData) { throw new NoImpl(0x64516e0); }
    [Rva(0x6456ea0)] public static void ReadCurve(Dictionary<string, object> valueMap, CurveTimeline timeline, int frameIndex) { throw new NoImpl(0x6456ea0); }
    [Rva(0x6451050)] public static float[] GetFloatArray(Dictionary<string, object> map, string name, float scale) { throw new NoImpl(0x6451050); }
    [Rva(0x6451380)] public static int[] GetIntArray(Dictionary<string, object> map, string name) { throw new NoImpl(0x6451380); }
    [Rva(0x64512b0)] public static float GetFloat(Dictionary<string, object> map, string name, float defaultValue) { throw new NoImpl(0x64512b0); }
    [Rva(0x6451540)] public static int GetInt(Dictionary<string, object> map, string name, int defaultValue) { throw new NoImpl(0x6451540); }
    [Rva(0x6450f70)] public static bool GetBoolean(Dictionary<string, object> map, string name, bool defaultValue) { throw new NoImpl(0x6450f70); }
    [Rva(0x6451610)] public static string GetString(Dictionary<string, object> map, string name, string defaultValue) { throw new NoImpl(0x6451610); }
    [Rva(0x645b3e0)] public static float ToColor(string hexString, int colorIndex, int expectedLength) { throw new NoImpl(0x645b3e0); }
    protected SkeletonJson() { } // Placeholder: for subclasses and for loading snapshots

    public partial class LinkedMesh
    {
        public string parent;
        public string skin;
        public int slotIndex;
        public MeshAttachment mesh;
        public bool inheritDeform;

        [Rva(0x644c910)] public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, string parent, bool inheritDeform) { throw new NoImpl(0x644c910); }
        protected LinkedMesh() { } // Placeholder: for subclasses and for loading snapshots
    }
}
