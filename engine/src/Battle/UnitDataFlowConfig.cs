using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UnitDataFlowConfig : MonoBehaviour
{
    public ModifierConfig[] _config;
    public List<Modifier> m_modifiers;

    [Rva(0xb3cd90)] public void Init(BattleCharacterData dataSource, Dictionary<string, TalentData> talentMap) { m_modifiers.Clear();foreach(var cfg in _config){var m=cfg.CreateModifier(dataSource,talentMap);if(!string.IsNullOrEmpty(m.targetKey) || !string.IsNullOrEmpty(m.rangeId))m_modifiers.Add(m);} }
    [Rva(0xb3cae0)] public Delta GetDelta(Blackboard blackboardSource, DataType target, string talentKey) { var d=new Delta{blackboard=new Blackboard(),rangeId=string.Empty};foreach(var m in m_modifiers){if(target==DataType.TALENT && (string.IsNullOrEmpty(m.targetTalentKey)||talentKey!=m.targetTalentKey))continue;m.Execute(ref d,blackboardSource,target);}return d; }
    [Rva(0xb3cf80)] public UnitDataFlowConfig() { throw new NoImpl(0xb3cf80); }

    public enum ModifyType
    {
        ASSIGN = 0,
        ADDITION = 1,
        MULTIPLIER = 2,
        SCALE_TO_ONE = 3,
        ASSIGN_STR = 4,
    }

    public enum DataType
    {
        TALENT = 0,
        SKILL = 1,
        TRAIT = 2,
    }

    public enum FormulaType
    {
        TWO = 0,
        THREE = 1,
    }

    public partial struct Modifier
    {
        public FormulaType formulaType;
        public DataType target;
        public string targetKey;
        public string targetTalentKey;
        public ModifyType modifyType;
        public float modifyValue;
        public float modifyValue2;
        public string modifyValueStr;
        public string rangeId;
        public static Modifier NULL;

        [Rva(0xb3b5b0)] public bool IsNull() { throw new NoImpl(0xb3b5b0); }
        [Rva(0xb3b5e0)] public void _ModifyBlackboard(ref Delta result, Blackboard blackboard, DataType target) { if(target!=this.target)return;if(formulaType==FormulaType.THREE){float v;switch(modifyType){case ModifyType.ADDITION:v=modifyValue2+modifyValue;break;case ModifyType.MULTIPLIER:v=modifyValue2*modifyValue;break;case ModifyType.SCALE_TO_ONE:v=(modifyValue-1f)*modifyValue2+1f;break;default:return;}result.blackboard.Assign(targetKey,v);return;}if(formulaType!=FormulaType.TWO)return;if(modifyType==ModifyType.ASSIGN){result.blackboard.Assign(targetKey,modifyValue);return;}if(modifyType==ModifyType.ASSIGN_STR){result.blackboard.Assign(targetKey,modifyValueStr);return;}if(!blackboard.TryGetFP(targetKey,out var orig))return;FP v2;switch(modifyType){case ModifyType.ADDITION:v2=orig+(FP)modifyValue;break;case ModifyType.MULTIPLIER:v2=orig*(FP)modifyValue;break;case ModifyType.SCALE_TO_ONE:v2=(FP)modifyValue*(orig-(FP)1)+(FP)1;break;default:return;}result.blackboard.Assign(targetKey,v2); }
        [Rva(0xb3b520)] public void Execute(ref Delta result, Blackboard blackboard, DataType target) { _ModifyBlackboard(ref result,blackboard,target);result.rangeId=rangeId; }
        static Modifier() { } // .cctor 0x527f60: static data is imported from original memory
    }

    public partial struct Delta
    {
        public Blackboard blackboard;
        public string rangeId;
        public static Delta NULL;

        [Rva(0xb3a350)] public bool IsNull() { return (blackboard==null || blackboard.Count==0) && string.IsNullOrEmpty(rangeId); }
        static Delta() { } // .cctor 0x527f60: static data is imported from original memory
    }

    public partial class ModifierConfig
    {
        public FormulaType _formulaType;
        public bool _acceptEmptyBB;
        public bool _validateSkillIndices;
        public int[] _skillIndices;
        public DataType _source;
        public string _sourceTalentKey;
        public string _sourceKey;
        public DataType _source2;
        public string _sourceTalentKey2;
        public string _sourceKey2;
        public DataType _target;
        public string _targetTalentKey;
        public string _targetKey;
        public bool _overrideRangeId;
        public ModifyType _type;

        public AdvancedInspector.HelpItem helpInfo
        {
            [Rva(0xb3ab60)] get { throw new NoImpl(0xb3ab60); }
        }
        public bool ValidateSkillIndices
        {
            [Rva(0xb3ab50)] get { return _validateSkillIndices; }
        }
        public bool IsFormulaType3
        {
            [Rva(0x526260)] get { return _formulaType == UnitDataFlowConfig.FormulaType.THREE; }
        }
        public bool IsTalentSource
        {
            [Rva(0xb3ab30)] get { throw new NoImpl(0xb3ab30); }
        }
        public bool IsTalentSource2
        {
            [Rva(0xb3ab10)] get { throw new NoImpl(0xb3ab10); }
        }
        public bool IsTalentTarget
        {
            [Rva(0xb3ab40)] get { return _target == UnitDataFlowConfig.DataType.TALENT; }
        }
        [Rva(0xb3a9e0)] public void GetSource(DataType dataType, BattleCharacterData dataSource, Dictionary<string, TalentData> talentMap, ref Blackboard blackboard, ref string rangeIdToOverride, string sourceTalentKey) { throw new NoImpl(0xb3a9e0); }
        [Rva(0xb3a3a0)] public Modifier CreateModifier(BattleCharacterData dataSource, Dictionary<string, TalentData> talentMap) { if(_validateSkillIndices && (_skillIndices==null || Array.IndexOf(_skillIndices,dataSource.mainSkillIndex)<0))return Modifier.NULL;Blackboard s=null;string range=string.Empty;switch(_source){case DataType.TALENT:if(talentMap.TryGetValue(_sourceTalentKey,out var td)){s=td.blackboard;range=td.rangeId;}break;case DataType.SKILL:s=dataSource.mainSkill.blackboard;range=dataSource.mainSkill.rangeId;break;case DataType.TRAIT:s=dataSource.trait.blackboard;range=dataSource.trait.rangeId;break;}var result=new Modifier{formulaType=_formulaType,target=_target,targetKey=_targetKey,targetTalentKey=_targetTalentKey,modifyType=_type,rangeId=_overrideRangeId?range:string.Empty};if(_formulaType==FormulaType.TWO){if(s==null)return Modifier.NULL;if(_type==ModifyType.ASSIGN_STR){if(!s.TryGetString(_sourceKey,out result.modifyValueStr))return Modifier.NULL;}else if(!s.TryGetFloat(_sourceKey,out result.modifyValue))return Modifier.NULL;return result;}if(_formulaType!=FormulaType.THREE)return Modifier.NULL;Blackboard s2=null;switch(_source2){case DataType.TALENT:if(talentMap.TryGetValue(_sourceTalentKey2,out var td)){s2=td.blackboard;_=td.rangeId;}break;case DataType.SKILL:s2=dataSource.mainSkill.blackboard;_=dataSource.mainSkill.rangeId;break;case DataType.TRAIT:s2=dataSource.trait.blackboard;_=dataSource.trait.rangeId;break;}if(_acceptEmptyBB){if(s==null){s=new Blackboard();s.Assign(_sourceKey,0f);}if(s2==null){s2=new Blackboard();s2.Assign(_sourceKey2,0f);}}if(s==null || s2==null || !s.TryGetFloat(_sourceKey,out result.modifyValue) || !s2.TryGetFloat(_sourceKey2,out result.modifyValue2))return Modifier.NULL;return result; }
        [Rva(0x52acc0)] public ModifierConfig() { }
    }
}
