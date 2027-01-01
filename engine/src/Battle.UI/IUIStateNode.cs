using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public partial interface IUIStateNode : StateMachine.IStateNode
{
    UIStateEnum uiState { get; }
    bool enablePause { get; }
    bool enableSpeedSwitch { get; }
    bool enableShowRange { get; }
    bool enablePerspectiveCanvas { get; }
    bool enableBackpress { get; }
    bool enableCameraDrag { get; }
    void OnInit(UIStateEnum state, UIStateMachine stateMachine);
}
