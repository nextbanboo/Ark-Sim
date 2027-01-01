using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class SendMouseEvents
{
    public static bool s_MouseUsed;
    public static HitInfo[] m_LastHit;
    public static HitInfo[] m_MouseDownHit;
    public static HitInfo[] m_CurrentHit;
    public static Camera[] m_Cameras;
    public static Func<KeyValuePair<int, Vector2>> s_GetMouseState;
    public static Vector2 s_MousePosition;
    public static bool s_MouseButtonPressedThisFrame;
    public static bool s_MouseButtonIsPressed;

    [Rva(0x6f2dd90)] [Visual] public static void UpdateMouse() { }
    [Rva(0x6f2dd40)] [Visual] public static void SetMouseMoved() { }
    [Rva(0x6f2c860)] [Visual] public static void DoSendMouseEvents(int skipRTCameras) { }
    [Rva(0x6f2d3a0)] [Visual] public static void SendEvents(int i, HitInfo hit) { }
    static SendMouseEvents() { } // .cctor 0x6f2e000: static data is imported from original memory
    protected SendMouseEvents() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct HitInfo
    {
        public GameObject target;
        public Camera camera;

        [Rva(0x6f2be90)] [Visual] public void SendMessage(string name) { }
        [Rva(0x6f2bec0)] [Visual] public static implicit operator bool(HitInfo exists) { return default; }
        [Rva(0x6f2be00)] [Visual] public static bool Compare(HitInfo lhs, HitInfo rhs) { return default; }
    }
}
