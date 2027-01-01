using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerPushMessage
{
    public const string PUSH_MSG_FIELD = "pushMessage";
    public string path;
    public Newtonsoft.Json.Linq.JObject payload;

    [Rva(0x2152b50)] public static PlayerPushMessage CreateFromJSON(JObjectWrapper jObj) { throw new NoImpl(0x2152b50); }
    [Rva(0x52acc0)] public PlayerPushMessage() { }
}
