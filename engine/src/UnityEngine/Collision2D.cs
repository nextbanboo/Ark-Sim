using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Collision2D
{
    public int m_Collider;
    public int m_OtherCollider;
    public int m_Rigidbody;
    public int m_OtherRigidbody;
    public Vector2 m_RelativeVelocity;
    public int m_Enabled;
    public int m_ContactCount;
    public ContactPoint2D[] m_ReusedContacts;
    public ContactPoint2D[] m_LegacyContacts;

    public Collider2D collider
    {
        [Rva(0x6f36d80)] [Visual] get { return default; }
    }
    public Rigidbody2D rigidbody
    {
        [Rva(0x6f36fb0)] [Visual] get { return default; }
    }
    public GameObject gameObject
    {
        [Rva(0x6f36e50)] [Visual] get { return default; }
    }
    public Vector2 relativeVelocity
    {
        [Rva(0x6f36f90)] [Visual] get { return default; }
    }
    [Rva(0x6f36cc0)] [Visual] public ContactPoint2D[] GetContacts_Internal() { return default; }
    [Rva(0x6f36ce0)] [Visual] public int GetContacts(ContactPoint2D[] contacts) { return default; }
    protected Collision2D() { } // Placeholder: for subclasses and for loading snapshots
}
