using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class SkeletonBinary
{
    public const int BONE_ROTATE = 0;
    public const int BONE_TRANSLATE = 1;
    public const int BONE_SCALE = 2;
    public const int BONE_SHEAR = 3;
    public const int SLOT_ATTACHMENT = 0;
    public const int SLOT_COLOR = 1;
    public const int SLOT_TWO_COLOR = 2;
    public const int PATH_POSITION = 0;
    public const int PATH_SPACING = 1;
    public const int PATH_MIX = 2;
    public const int CURVE_LINEAR = 0;
    public const int CURVE_STEPPED = 1;
    public const int CURVE_BEZIER = 2;
    public AttachmentLoader attachmentLoader;
    public List<SkeletonJson.LinkedMesh> linkedMeshes;
    public static TransformMode[] TransformModeValues;
    public static bool useLazyLoad;

    public float Scale { get; set; }
    [Rva(0x6446ce0)] public SkeletonBinary(Atlas[] atlasArray) { throw new NoImpl(0x6446ce0); }
    [Rva(0x6446dd0)] public SkeletonBinary(AttachmentLoader attachmentLoader) { throw new NoImpl(0x6446dd0); }
    [Rva(0x6446380)] public SkeletonData ReadSkeletonData(string path) { throw new NoImpl(0x6446380); }
    [Rva(0x6441530)] public static string GetVersionString(System.IO.Stream file) { throw new NoImpl(0x6441530); }
    [Rva(0x6444290)] public SkeletonData ReadSkeletonData(System.IO.Stream file) { throw new NoImpl(0x6444290); }
    [Rva(0x64464e0)] public Skin ReadSkin(SkeletonInput input, SkeletonData skeletonData, bool defaultSkin, bool nonessential) { throw new NoImpl(0x64464e0); }
    [Rva(0x6443100)] public Attachment ReadAttachment(SkeletonInput input, SkeletonData skeletonData, Skin skin, int slotIndex, string attachmentName, bool nonessential) { throw new NoImpl(0x6443100); }
    [Rva(0x64469a0)] public Vertices ReadVertices(SkeletonInput input, int vertexCount) { throw new NoImpl(0x64469a0); }
    [Rva(0x6444080)] public float[] ReadFloatArray(SkeletonInput input, int n, float scale) { throw new NoImpl(0x6444080); }
    [Rva(0x6444190)] public int[] ReadShortArray(SkeletonInput input) { throw new NoImpl(0x6444190); }
    [Rva(0x6443020)] public Animation ReadAnimation(Animation anim, byte[] buffer, SkeletonData skeletonData, ExposedList<string> strings) {
        // The format is the public Spine 3.8 binary. Battles only need events and total length, so other timelines are skipped and dropped. The original also reads an animation on first use
        int p = 0; float duration = 0f;
        int Var() { int b = buffer[p++], r = b & 0x7F; for (int shift = 7; (b & 0x80) != 0 && shift <= 28; shift += 7) { b = buffer[p++]; r |= (b & 0x7F) << shift; } return r; }
        float F() { var v = System.Buffers.Binary.BinaryPrimitives.ReadSingleBigEndian(new ReadOnlySpan<byte>(buffer, p, 4)); p += 4; return v; }
        void Curve(int i, int n) { if (i < n - 1 && buffer[p++] == CURVE_BEZIER) p += 16; }
        string Str() { int n = Var(); if (n == 0) return null; if (n == 1) return ""; var v = System.Text.Encoding.UTF8.GetString(buffer, p, n - 1); p += n - 1; return v; }
        void Frames(int n, int after, bool curve) { float t = 0f; for (int i = 0; i < n; i++) { t = F(); p += after; if (curve) Curve(i, n); } duration = Math.Max(duration, t); }
        string name = Str();
        for (int n = Var(); n > 0; n--) { Var(); for (int nn = Var(); nn > 0; nn--) { int kind = buffer[p++], count = Var(); if (kind == SLOT_ATTACHMENT) { float t = 0f; for (int i = 0; i < count; i++) { t = F(); Var(); } duration = Math.Max(duration, t); } else Frames(count, kind == SLOT_TWO_COLOR ? 8 : 4, true); } }
        for (int n = Var(); n > 0; n--) { Var(); for (int nn = Var(); nn > 0; nn--) { int kind = buffer[p++], count = Var(); Frames(count, kind == BONE_ROTATE ? 4 : 8, true); } }
        for (int n = Var(); n > 0; n--) { Var(); Frames(Var(), 11, true); }
        for (int n = Var(); n > 0; n--) { Var(); Frames(Var(), 16, true); }
        for (int n = Var(); n > 0; n--) { Var(); for (int nn = Var(); nn > 0; nn--) { int kind = buffer[p++], count = Var(); Frames(count, kind == PATH_MIX ? 8 : 4, true); } }
        for (int n = Var(); n > 0; n--) { Var(); for (int nn = Var(); nn > 0; nn--) { Var(); for (int k = Var(); k > 0; k--) { Var(); int count = Var(); float t = 0f; for (int i = 0; i < count; i++) { t = F(); int end = Var(); if (end != 0) { Var(); p += 4 * end; } Curve(i, count); } duration = Math.Max(duration, t); } } }
        int orders = Var(); for (int i = 0; i < orders; i++) { float t = F(); for (int k = Var(); k > 0; k--) { Var(); Var(); } duration = Math.Max(duration, t); }
        var timelines = new ExposedList<Timeline>(1); int events = Var();
        if (events > 0)
        {
            var line = new EventTimeline(events);
            for (int i = 0; i < events; i++)
            {
                float time = F(); var data = skeletonData.events.Items[Var()]; int raw = Var(); var e = new Event(time, data) { Int = (int)((uint)raw >> 1) ^ -(raw & 1), Float = F() }; e.String = buffer[p++] != 0 ? Str() : data.String;
                if (data.AudioPath != null) { e.Volume = F(); e.Balance = F(); } line.SetFrame(i, e);
            }
            timelines.Add(line); duration = Math.Max(duration, line.Frames[events - 1]);
        }
        return new Animation(name, timelines, duration);
    }
    [Rva(0x64415f0)] public Animation ReadAnimation(string name, SkeletonInput input, SkeletonData skeletonData) { throw new NoImpl(0x64415f0); }
    [Rva(0x6443f90)] public void ReadCurve(SkeletonInput input, int frameIndex, CurveTimeline timeline) { throw new NoImpl(0x6443f90); }
    static SkeletonBinary() { } // .cctor 0x6446c40: static data is imported from original memory
    protected SkeletonBinary() { } // Placeholder: for subclasses and for loading snapshots

    public partial class Vertices
    {
        public int[] bones;
        public float[] vertices;

        [Rva(0x52acc0)] public Vertices() { }
    }

    public partial class SkeletonInput
    {
        public byte[] chars;
        public byte[] bytesBigEndian;
        public ExposedList<string> strings;
        public System.IO.Stream input;

        [Rva(0x6450ed0)] public SkeletonInput(System.IO.Stream input) { throw new NoImpl(0x6450ed0); }
        [Rva(0x6450810)] public byte ReadByte() { throw new NoImpl(0x6450810); }
        [Rva(0x6450cf0)] public sbyte ReadSByte() { throw new NoImpl(0x6450cf0); }
        [Rva(0x64507c0)] public bool ReadBoolean() { throw new NoImpl(0x64507c0); }
        [Rva(0x6450860)] public float ReadFloat() { throw new NoImpl(0x6450860); }
        [Rva(0x6450c20)] public int ReadInt() { throw new NoImpl(0x6450c20); }
        [Rva(0x6450ab0)] public int ReadInt(bool optimizePositive) { throw new NoImpl(0x6450ab0); }
        [Rva(0x6450de0)] public string ReadString() { throw new NoImpl(0x6450de0); }
        [Rva(0x6450d80)] public string ReadStringRef() { throw new NoImpl(0x6450d80); }
        [Rva(0x64509d0)] public void ReadFully(byte[] buffer, int offset, int length) { throw new NoImpl(0x64509d0); }
        [Rva(0x6450540)] public string GetVersionString() { throw new NoImpl(0x6450540); }
        protected SkeletonInput() { } // Placeholder: for subclasses and for loading snapshots
    }
}
