using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class SpriteRenderer : Renderer
{
    public UnityEngine.Events.UnityEvent<SpriteRenderer> m_SpriteChangeEvent;

    public Vector2 size
    {
        [Rva(0x6ee0ef0)] [Visual] set { }
    }
    public Color color
    {
        [Rva(0x6ee0db0)] [Visual] get { return default; }
        [Rva(0x6ee0e50)] [Visual] set { }
    }
    [Rva(0x6ee0ce0)] [Visual] public void InvokeSpriteChanged() { }
    protected SpriteRenderer() { } // Placeholder: for subclasses and for loading snapshots
}
