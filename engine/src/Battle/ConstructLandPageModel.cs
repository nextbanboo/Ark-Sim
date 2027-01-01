using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ConstructLandPageModel
{
    public string topicId;
    public string nodeId;
    public Torappu.Scripts.UI.ConstructLand.SandboxV2ConstructDetailModel detailModel;
    public Newtonsoft.Json.Linq.JArray sceneOperations;
    public Dictionary<int, Dictionary<string, int>> catchedAnimals;

    [Rva(0x708b90)] public void AddOperation(Newtonsoft.Json.Linq.JObject operationData) { throw new NoImpl(0x708b90); }
    [Rva(0x708bb0)] public void Init(string topicId, string nodeId) { this.topicId = topicId; }
    [Rva(0x708bf0)] public ConstructLandPageModel() { throw new NoImpl(0x708bf0); }
}
