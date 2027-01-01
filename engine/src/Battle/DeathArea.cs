using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeathArea : MonoBehaviour
{
    public const int EXTEND_LENGTH = 2;
    public BoxCollider2D _up;
    public BoxCollider2D _down;
    public BoxCollider2D _left;
    public BoxCollider2D _right;

    [Rva(0x76f8e0)] public void UpdateToMatch(Map map) { throw new NoImpl(0x76f8e0); }
    [Rva(0x76f870)] public void RecalculateSize() { throw new NoImpl(0x76f870); }
    [Rva(0x52c1c0)] public DeathArea() { }
}
