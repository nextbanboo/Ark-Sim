using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct DialogueActionCommand
{
    public string actionId;
    public ActionArray actionArray;
    public List<Blackboard.DataPair> blackboard;

}
