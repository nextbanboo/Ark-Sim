using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SpriteHub : MonoISpriteHub
{
    public bool _caseSensitive;
    public Sprite[] _sprites;
    public Dictionary<string, Sprite> m_spriteHub;

    [Rva(0x1befe70)] public IEnumerator<KeyValuePair<string, Sprite>> GetEnumerator() { throw new NoImpl(0x1befe70); }
    [Rva(0x1beff10)] public bool TryGetSprite(string id, out Sprite sprite) { throw new NoImpl(0x1beff10); }
    [Rva(0x1beffe0)] public void _InitIfNot() { throw new NoImpl(0x1beffe0); }
    [Rva(0x1be1610)] public SpriteHub() { throw new NoImpl(0x1be1610); }
}
