using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithExCludeWhenSucceeded : Torappu.Battle.AdvancedSelectorWithValidatorFilter
{
    public Torappu.ListSet<Torappu.Battle.Entity> m_succeededTargetList;

    [Rva(0xa2c050)] public override void Awake() { base.Awake(); ClearSucceededTarget(); }
    [Rva(0xa2c220)] public override void OnPostFilter(List<Torappu.Battle.Entity> candidates) { for (int i = candidates.Count - 1; i >= 0; i--) if (m_succeededTargetList.Contains(candidates[i])) candidates.RemoveAt(i); base.OnPostFilter(candidates); }
    [Rva(0xa2c140)] public override Torappu.ReusableList<Torappu.Battle.Entity> DoFindTargets_DISPOSE(Vector2 pos) { var r = base.DoFindTargets_DISPOSE(pos); if (r.Count == 0) { ClearSucceededTarget(); r.Dispose(); r = base.DoFindTargets_DISPOSE(pos); } return r; }
    [Rva(0xa2bfb0)] public void AddSucceededTarget(Torappu.Battle.Entity target) { m_succeededTargetList.Add(target); }
    [Rva(0xa2c0c0)] public void ClearSucceededTarget() { m_succeededTargetList.Clear(); }
    [Rva(0xa2c360)] public AdvancedSelectorWithExCludeWhenSucceeded() { throw new NoImpl(0xa2c360); }
}
