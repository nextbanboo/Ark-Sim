using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeNode
{
    public RoguelikeNodePosition pos;
    public List<RoguelikeNodeLine> next;
    public RoguelikeEventType type;
    public int nodeDisplaySubType;
    public long fts;
    public PlayerNodeDetailContent realContent;
    public List<string> attach;
    public RoguelikeShop shop;
    public List<PlayerRoguelikePendingEvent.SceneContent> scenes;
    public string stage;
    public PlayerNodeForesightType visibility;
    public PlayerNodeRollInfo refresh;

    [Rva(0x225d610)] public PlayerRoguelikeNode() { throw new NoImpl(0x225d610); }
}
