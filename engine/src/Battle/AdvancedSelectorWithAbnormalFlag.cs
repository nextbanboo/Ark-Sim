using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithAbnormalFlag : AdvancedSelector
{
    public bool _abnormalFlagExcluded;
    public AbnormalFlag[] _abnormalFlags;
    public bool _filterAbnormalImmune;

    [Rva(0xa2a3c0)] public override void OnPostFilter(List<Entity> candidates) { if((_abnormalFlags?.Length??0)>0)for(int i=(candidates?.Count??0)-1;i>=0;i--){bool match=false;for(int j=0;j<(_abnormalFlags?.Length??0);j++){if(!_filterAbnormalImmune&&candidates[i].attributes.GetAbnormalFlag(_abnormalFlags[j]))match=true;else if(_filterAbnormalImmune&&candidates[i].attributes.GetAbnormalImmune(_abnormalFlags[j]))match=true;}if(match==_abnormalFlagExcluded)candidates.RemoveAt(i);}base.OnPostFilter(candidates); }
    [Rva(0xa2a640)] public AdvancedSelectorWithAbnormalFlag() { throw new NoImpl(0xa2a640); }
}
