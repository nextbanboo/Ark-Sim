using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithTagAndBuffKey : AdvancedSelector
{
    public bool _tagExcluded;
    public string _filterTag;
    public List<string> _filterTagList;
    public bool _buffKeyExcluded;
    public string _buffKey;
    public List<string> _buffs;
    public bool _checkOrInsteadOfAnd;
    public bool _filterBuffSource;
    public bool _filterTokenHost;

    public bool buffsNotEmpty
    {
        [Rva(0xa31950)] get { throw new NoImpl(0xa31950); }
    }
    [Rva(0xa31570)] public override void OnPostFilter(List<Entity> candidates) { ConditionFilter(candidates);base.OnPostFilter(candidates); }
    [Rva(0xa31080)] public void ConditionFilter(List<Entity> candidates) { if(!string.IsNullOrEmpty(_filterTag))for(int i=(candidates?.Count??0)-1;i>=0;i--)if(candidates[i].CheckHasFilterTag(_filterTag)==_tagExcluded)candidates.RemoveAt(i);if(_filterTagList.Count>0)foreach(var tag in _filterTagList)for(int i=(candidates?.Count??0)-1;i>=0;i--)if(candidates[i].CheckHasFilterTag(tag)==_tagExcluded)candidates.RemoveAt(i);_CheckBuff(candidates,_buffKey);if((_buffs?.Count??0)==0)return;if(_checkOrInsteadOfAnd){for(int i=(candidates?.Count??0)-1;i>=0;i--){bool b=_filterBuffSource?candidates[i].CheckOneOfFilterBuffsFromCertainSource(_buffs,owner):candidates[i].CheckOneOfFilterBuffs(_buffs);if(b==_buffKeyExcluded)candidates.RemoveAt(i);}}else for(int i=0;i<_buffs.Count;i++)_CheckBuff(candidates,_buffs[i]); }
    [Rva(0xa31600)] public void _CheckBuff(List<Entity> candidates, string buffKey) { if(string.IsNullOrEmpty(buffKey))return;for(int i=(candidates?.Count??0)-1;i>=0;i--){if(_filterTokenHost){var e=candidates[i] as Character;var c=owner as Character;if(e==null||c==null||e.tokenOrHostUid!=c.tokenOrHostUid){candidates.RemoveAt(i);continue;}}bool b=_filterBuffSource?candidates[i].ContainsBuffFromCertainSource(buffKey,owner):candidates[i].ContainsBuff(buffKey);if(b==_buffKeyExcluded)candidates.RemoveAt(i);} }
    [Rva(0xa31870)] public AdvancedSelectorWithTagAndBuffKey() { throw new NoImpl(0xa31870); }
}
