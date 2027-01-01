using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct TextGenerationSettings
{
    public Font font;
    public Color color;
    public int fontSize;
    public float lineSpacing;
    public bool richText;
    public float scaleFactor;
    public FontStyle fontStyle;
    public TextAnchor textAnchor;
    public bool alignByGeometry;
    public bool resizeTextForBestFit;
    public int resizeTextMinSize;
    public int resizeTextMaxSize;
    public bool updateBounds;
    public VerticalWrapMode verticalOverflow;
    public HorizontalWrapMode horizontalOverflow;
    public Vector2 generationExtents;
    public Vector2 pivot;
    public bool generateOutOfBounds;
    public bool enablePunctuationLineBreaking;
    public string punctuationLineBreakingRulesPayload;

    [Rva(0x6f78cf0)] [Visual] public bool CompareColors(Color left, Color right) { return default; }
    [Rva(0x6f78d70)] [Visual] public bool CompareVector2(Vector2 left, Vector2 right) { return default; }
    [Rva(0x6f78dc0)] [Visual] public bool Equals(TextGenerationSettings other) { return default; }
}
