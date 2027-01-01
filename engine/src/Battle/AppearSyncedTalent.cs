using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle;

public partial class AppearSyncedTalent : Talent
{
    [Rva(0x9dcc30)] public override void DoAttach() { if (owner != null) owner.eventPool.On(Entity.Event.ON_APPEAR_OR_DISAPPEAR, _OnAppearOrDisappear); base.DoAttach(); }
    [Rva(0x9dcdf0)] public override void DoDetach() { if (owner != null) owner.eventPool.Remove(Entity.Event.ON_APPEAR_OR_DISAPPEAR, _OnAppearOrDisappear); base.DoDetach(); }
    [Rva(0x9dd090)] public void _OnAppearOrDisappear(object arg) { if (arg is not bool b) return; if (b) { if (m_ability.isAttached) m_ability.DoDetach(); } else if (!m_ability.isAttached) m_ability.DoAttach(owner); }
    [Rva(0x9dd250)] public AppearSyncedTalent() { throw new NoImpl(0x9dd250); }
}
