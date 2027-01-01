namespace UnityEngine;

public partial class WaitForSecondsRealtime : CustomYieldInstruction
{
    public float waitTime; public float m_WaitUntilTime = -1f;
    public override bool keepWaiting { [Rva(0x6eed130)] get { if (m_WaitUntilTime < 0f) m_WaitUntilTime = Time.realtimeSinceStartup + waitTime; bool wait = Time.realtimeSinceStartup < m_WaitUntilTime; if (!wait) Reset(); return wait; } }
    [Rva(0x6eed100)] public WaitForSecondsRealtime(float time) { waitTime = time; }
    [Rva(0x6eed0f0)] public override void Reset() { m_WaitUntilTime = -1f; }
}
