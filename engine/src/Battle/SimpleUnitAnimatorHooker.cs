using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SimpleUnitAnimatorHooker : UnitAnimatorHooker
{
    public string[] _excludeAnimKeys;
    public ReplacePair[] _replaceAnimPairs;
    public DisableAnimSwitchSetting[] _disableSwitchSettings;
    public List<ReplacePair> m_replaceAnimPairs;
    public List<string> m_excludeAnimKeys;

    [Rva(0x63d360)] public override bool TryHookAnimation(string animKey, out string newAnimKey) { if (CollectionExtensions.ContainsItem(m_excludeAnimKeys, animKey)) { newAnimKey = null; return true; } for (int i = 0; i < m_replaceAnimPairs.Count; i++) if (string.Equals(m_replaceAnimPairs[i].fromAnimKey, animKey)) { newAnimKey = m_replaceAnimPairs[i].toAnimKey; return true; } newAnimKey = animKey; return true; }
    [Rva(0x63d480)] public override bool ValidateAnimSwitchable(string sourceAnimName, string targetAnimName) { if (string.IsNullOrEmpty(targetAnimName)) return false; for (int i = 0; i < CollectionExtensions.SafeCount(_disableSwitchSettings); i++) if (string.Equals(_disableSwitchSettings[i].targetAnimName, targetAnimName) && string.Equals(_disableSwitchSettings[i].sourceAnimName, sourceAnimName)) return false; return true; }
    [Rva(0x63d050)] public void ChangeReplaceAnimPairs(ReplacePair[] changeAnimPairs, bool isOverwrite) { if (isOverwrite) { m_replaceAnimPairs.Clear(); m_replaceAnimPairs.AddRange(changeAnimPairs); return; } foreach (var p in changeAnimPairs) { int i = 0; while (i < m_replaceAnimPairs.Count && !string.Equals(m_replaceAnimPairs[i].fromAnimKey, p.fromAnimKey)) i++; if (i < m_replaceAnimPairs.Count) m_replaceAnimPairs[i] = p; else m_replaceAnimPairs.Add(p); } }
    [Rva(0x63cef0)] public void ChangeExcludeAnimKeys(string[] changeAnimKeys, bool isOverwrite) { if (isOverwrite) { m_excludeAnimKeys.Clear(); m_excludeAnimKeys.AddRange(changeAnimKeys); return; } int n = CollectionExtensions.SafeCount(changeAnimKeys); for (int i = 0; i < n; i++) if (!m_excludeAnimKeys.Contains(changeAnimKeys[i])) m_excludeAnimKeys.Add(changeAnimKeys[i]); }
    [Rva(0x63d290)] public void RemoveExcludeAnimKeys(string[] removeAnimKeys) { int n = CollectionExtensions.SafeCount(removeAnimKeys); for (int i = 0; i < n; i++) m_excludeAnimKeys.Remove(removeAnimKeys[i]); }
    [Rva(0x63d230)] public void RemoveExcludeAnimKey(string removeAnimKey) { m_excludeAnimKeys.Remove(removeAnimKey); }
    [Rva(0x63ce10)] public void Awake() { m_replaceAnimPairs.Clear(); m_replaceAnimPairs.AddRange(_replaceAnimPairs); m_excludeAnimKeys.Clear(); m_excludeAnimKeys.AddRange(_excludeAnimKeys); }
    [Rva(0x63d570)] public SimpleUnitAnimatorHooker() { _excludeAnimKeys = new string[0]; _replaceAnimPairs = new ReplacePair[0]; _disableSwitchSettings = new DisableAnimSwitchSetting[0]; m_replaceAnimPairs = new List<ReplacePair>(); m_excludeAnimKeys = new List<string>(); }

    public partial struct ReplacePair
    {
        public string fromAnimKey;
        public string toAnimKey;

    }

    public partial struct DisableAnimSwitchSetting
    {
        public string sourceAnimName;
        public string targetAnimName;

    }
}
