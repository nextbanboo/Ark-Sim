using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class WdslmsStandAbility : EmptyAbility
{
    public bool _isHost;
    public Enemy m_host;
    public List<Enemy> m_stands;
    public List<Enemy> m_actionTargets;

    public bool isHost
    {
        [Rva(0x10630e0)] get { return _isHost; }
    }
    public Enemy host
    {
        [Rva(0x1063080)] get { return m_host; }
    }
    public List<Enemy> stands
    {
        [Rva(0x1063140)] get { return m_stands; }
    }
    [Rva(0x1062f10)] public void SetIsHost(bool value) { _isHost = value; }
    [Rva(0x1062660)] public void RegisterHost(Enemy host) { throw new NoImpl(0x1062660); }
    [Rva(0x10626f0)] public void RegisterStand(Enemy stand) { throw new NoImpl(0x10626f0); }
    [Rva(0x1062400)] public void CopyStandList(WdslmsStandAbility hostAbility) { throw new NoImpl(0x1062400); }
    [Rva(0x1062790)] public bool RunActions(ActionsTargetType targetType, Torappu.Battle.Action.ActionNode[] actions, Torappu.Battle.Action.ActionNode.SourceType sourceType, Blackboard blackboard) { throw new NoImpl(0x1062790); }
    [Rva(0x1062530)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0x1062530); }
    [Rva(0x1062f80)] public WdslmsStandAbility() { throw new NoImpl(0x1062f80); }

    public enum ActionsTargetType
    {
        HOST = 0,
        STANDS = 1,
        STANDS_EXCEPT_SELF = 2,
        SELF_WITH_HOST_AS_SOURCE = 3,
    }
}
