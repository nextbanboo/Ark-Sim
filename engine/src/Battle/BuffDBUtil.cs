using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BuffDBUtil
{
    [Rva(0xb71cd0)] public static bool TryGetBuff(string key, out BuffConfig result, List<Blackboard.DataPair> externalBlackboard)
    {
        if (!TryGetBuffData(key, out var data) || !TryGetTemplate(data.templateKey, out var template))
        {
            result = default;
            return false;
        }
        result = new BuffConfig { data = data.DeepClone(), template = template };
        if (externalBlackboard != null)
        {
            var entries = result.data.blackboard;
            Blackboard.MergeTo(ref entries, externalBlackboard);
            result.data.blackboard = entries;
        }
        return true;
    }
    [Rva(0xb71ee0)] public static bool TryGetBuff(BuffData data, out BuffConfig result) { if (data.loadFromDB) return TryGetBuff(data.buffKey, out result, data.blackboard); if (TryGetTemplate(data.templateKey, out BuffTemplate template)) { result = new BuffConfig { template = template, data = data }; return true; } result = default; return false; }
    [Rva(0xb71c00)] public static bool TryGetBuffData(string key, out BuffData data)
    {
        return BuffDB.instance.TryGetValue(key, out data);
    }
    [Rva(0xb72000)] public static bool TryGetTemplate(string key, out BuffTemplate template)
    {
        if (string.IsNullOrEmpty(key))
        {
            template = null;
            return false;
        }
        var options = Torappu.DB.DBOptions.GetInstanceSafe();
        if (options != null && options.mode == Torappu.DB.DBOptions.Mode.PRODUCTION
            && !Torappu.Config.RemoteConfig.instance.disableBuffTemplateDB)
        {
            if (!BuffTemplateDB.instance.TryGetValue(key, out var data))
            {
                DLog.LogError(string.Concat("Buff template not found, key: ", key));
                template = null;
                return false;
            }
            template = data;
            return true;
        }

        return _TryGetBuffTemplateFromBuffDB(key, out template);
    }
    [Rva(0xb72290)] public static bool _TryGetBuffTemplateFromBuffDB(string key, out BuffTemplate template)
    {
        var db = BuffDB.instance;
        if (db.m_buffTemplates == null)
        {
            db.m_buffTemplates = new Dictionary<string, BuffTemplate>();
            LoadBuffTemplateDirectly(ref db.m_buffTemplates);
        }
        bool found = db.m_buffTemplates.TryGetValue(key, out template);
        if (!found) DLog.LogError(string.Concat("Buff template not found, key: ", key));
        return found;
    }
    [Rva(0xb724b0)] public static bool _TryGetBuffTemplateFromTemplateDB(string key, out BuffTemplate templateData) { throw new NoImpl(0xb724b0); }
    [Rva(0xb717c0)] public static void LoadBuffTemplateDirectly(ref Dictionary<string, BuffTemplate> buffTemplate) { throw new NoImpl(0xb717c0); }
    public static bool CheckEqualE<T>(T data, T data2) { throw new NoImpl(0x0); }
}
