using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class OperaController
{
    public List<Torappu.Battle.Opera.OperaCommand> m_commands;
    public bool m_isLocked;
    public CoroutineId m_coroutine;
    public List<System.Action> m_nodesOnCompletedCallback;
    public object m_param;

    public object param
    {
        [Rva(0xb63f90)] get { return m_param; }
    }
    [Rva(0xb639e0)] public void PlayOpera(string key, object param) { throw new NoImpl(0xb639e0); }
    [Rva(0xb63620)] public void Init(string config, out CameraController.PostprocessMask mask) { throw new NoImpl(0xb63620); }
    [Rva(0xb63e40)] public void _LoadConfigIfNot(string configPath) { throw new NoImpl(0xb63e40); }
    [Rva(0xb63850)] public static List<Torappu.Battle.Opera.OperaCommand> LoadOperaCommands(string configPath) { throw new NoImpl(0xb63850); }
    [Rva(0xb634d0)] public void Clear() { throw new NoImpl(0xb634d0); }
    [Rva(0xb63d30)] public void _Complete() { throw new NoImpl(0xb63d30); }
    [Rva(0xb63ed0)] public OperaController() { throw new NoImpl(0xb63ed0); }
    [Rva(0xb63d20)] public void _PlayOpera_b__7_0() { throw new NoImpl(0xb63d20); }
}
