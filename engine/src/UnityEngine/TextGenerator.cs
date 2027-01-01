using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class TextGenerator : IDisposable
{
    public const string k_DefaultPunctuationLineBreakingRulesPayload = "D\n";
    public static string s_PunctuationLineBreakingRulesPayload;
    public nint m_Ptr;
    public string m_LastString;
    public TextGenerationSettings m_LastSettings;
    public bool m_HasGenerated;
    public TextGenerationError m_LastValid;
    public List<UIVertex> m_Verts;
    public List<UICharInfo> m_Characters;
    public List<UILineInfo> m_Lines;
    public bool m_CachedVerts;
    public bool m_CachedCharacters;
    public bool m_CachedLines;

    public int characterCountVisible
    {
        [Rva(0x6f7a8a0)] [Visual] get { return default; }
    }
    public IList<UIVertex> verts
    {
        [Rva(0x6f7ab20)] [Visual] get { return default; }
    }
    public IList<UICharInfo> characters
    {
        [Rva(0x6f7a920)] [Visual] get { return default; }
    }
    public IList<UILineInfo> lines
    {
        [Rva(0x6f7a9d0)] [Visual] get { return default; }
    }
    public Rect rectExtents
    {
        [Rva(0x6f7aa90)] [Visual] get { return default; }
    }
    public int vertexCount
    {
        [Rva(0x6f7aae0)] [Visual] get { return default; }
    }
    public int characterCount
    {
        [Rva(0x6f7a8e0)] [Visual] get { return default; }
    }
    public int lineCount
    {
        [Rva(0x6f7a990)] [Visual] get { return default; }
    }
    [Rva(0x6f7a160)] [Visual] public static void SyncPunctuationLineBreakingRules(bool enabled, string rulesPayload) { }
    [Rva(0x6f7a730)] [Visual] public TextGenerator() { }
    [Rva(0x6f7a5c0)] [Visual] public TextGenerator(int initialCapacity) { }
    [Rva(0x6f7a230)] [Visual] void IDisposable.Dispose() { }
    [Rva(0x6f7a290)] [Visual] public TextGenerationSettings ValidatedSettings(TextGenerationSettings settings) { return default; }
    [Rva(0x6f794d0)] [Visual] public void Invalidate() { }
    [Rva(0x6f791f0)] [Visual] public void GetCharacters(List<UICharInfo> characters) { }
    [Rva(0x6f79240)] [Visual] public void GetLines(List<UILineInfo> lines) { }
    [Rva(0x6f79410)] [Visual] public void GetVertices(List<UIVertex> vertices) { }
    [Rva(0x6f79350)] [Visual] public float GetPreferredWidth(string str, TextGenerationSettings settings) { return default; }
    [Rva(0x6f79290)] [Visual] public float GetPreferredHeight(string str, TextGenerationSettings settings) { return default; }
    [Rva(0x6f79a10)] [Visual] public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context) { return default; }
    [Rva(0x6f7a0b0)] [Visual] public bool Populate(string str, TextGenerationSettings settings) { return default; }
    [Rva(0x6f79900)] [Visual] public TextGenerationError PopulateWithError(string str, TextGenerationSettings settings) { return default; }
    [Rva(0x6f794e0)] [Visual] public TextGenerationError PopulateAlways(string str, TextGenerationSettings settings) { return default; }
    [Rva(0x6f79460)] [Visual] public static nint Internal_Create() { return default; }
    [Rva(0x6f79490)] [Visual] public static void Internal_Destroy(nint ptr) { }
    [Rva(0x6f7a120)] [Visual] public static void SetHgPunctuationLineBreakingRules(string rulesPayload) { }
    [Rva(0x6f79f20)] [Visual] public bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, bool enablePunctuationLineBreaking, out uint error) { error = default; return default; }
    [Rva(0x6f79d10)] [Visual] public bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, bool enablePunctuationLineBreaking, out TextGenerationError error) { error = default; return default; }
    [Rva(0x6f79410)] [Visual] public void GetVerticesInternal(object vertices) { }
    [Rva(0x6f791f0)] [Visual] public void GetCharactersInternal(object characters) { }
    [Rva(0x6f79240)] [Visual] public void GetLinesInternal(object lines) { }
}
