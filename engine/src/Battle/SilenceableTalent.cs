using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SilenceableTalent : Talent
{
    public bool _isSilenceable;
    public bool m_isManuallyAttached;

    [Rva(0xa07880)] public override void DoAttach() { _UpdateInternalAbilityAttachStatus(true);if(owner==null)return;owner.attributes.onAbnormalFlagDirty-=_OnAbnormalFlagPossiblyChanged;owner.attributes.onAbnormalFlagDirty+=_OnAbnormalFlagPossiblyChanged; }
    [Rva(0xa07b30)] public override void DoDetach() { if(owner!=null)owner.attributes.onAbnormalFlagDirty-=_OnAbnormalFlagPossiblyChanged;_UpdateInternalAbilityAttachStatus(false); }
    [Rva(0xa07f30)] public void _UpdateInternalAbilityAttachStatus(bool isManuallyAttached) { m_isManuallyAttached=isManuallyAttached;bool silenced=_isSilenceable&&(owner==null||owner.isSilenced),finishing=owner!=null&&owner.isNotAliveAndStartFinishing;if(m_isManuallyAttached&&!silenced&&!finishing){if(!ability.isAttached)ability.Attach(owner);}else if(ability.isAttached)ability.Detach(); }
    [Rva(0xa07eb0)] public void _OnAbnormalFlagPossiblyChanged(AbnormalFlag abnormalFlag) { _UpdateInternalAbilityAttachStatus(m_isManuallyAttached); }
    [Rva(0xa07cf0)] public override void OnRecycle() { if(owner!=null)owner.attributes.onAbnormalFlagDirty-=_OnAbnormalFlagPossiblyChanged; }
    [Rva(0xa08120)] public SilenceableTalent() { _isSilenceable=true; }
}
