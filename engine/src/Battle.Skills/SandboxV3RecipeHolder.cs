using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Skills;

public sealed partial class SandboxV3RecipeHolder : BasicSkill.Behaviour, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
{
    public bool _disableSpRecoverWhenRecipeInvalid;
    public RecipeType _recipeType;
    public SandboxV3ProcessRecipeData m_recipe;
    public List<SandboxV3ProcessRecipeData> m_validRecipes;
    public Torappu.Battle.GameMode.GameModeFactory.SandboxV3GameMode m_gameMode;
    public bool m_registeredAsModifier;
    public PeriodicTimer m_tickTimer;
    public bool m_processEnabled;
    public bool m_isSingleOutputRecipe;
    public bool m_stopWorkingNoticed;
    public bool m_waitDamage;
    public Action<SandboxV3RecipeHolder> onRecipeChanged;
    public Action<SandboxV3RecipeHolder> onProcessEnableChanged;

    public bool stopWorkingNoticed
    {
        [Rva(0xd97810)] get { return m_stopWorkingNoticed; }
        [Rva(0xd97c50)] set { m_stopWorkingNoticed = value; }
    }
    public SandboxV3ProcessRecipeData recipe
    {
        [Rva(0xd97750)] get { return m_recipe; }
        [Rva(0xd97af0)] set { m_recipe = value; }
    }
    public int recipeIndex
    {
        [Rva(0xd975e0)] get { throw new NoImpl(0xd975e0); }
        [Rva(0xd97a70)] set { throw new NoImpl(0xd97a70); }
    }
    public int recipeCnt
    {
        [Rva(0xd97570)] get { throw new NoImpl(0xd97570); }
    }
    public RecipeType recipeType
    {
        [Rva(0xd976f0)] get { return _recipeType; }
    }
    public bool processEnabled
    {
        [Rva(0xd97510)] get { return m_processEnabled; }
    }
    public bool holderEnabled
    {
        [Rva(0xd97370)] get { return m_processEnabled; }
    }
    public bool canSwitchEnable
    {
        [Rva(0xd97240)] get { return m_recipe != null; }
    }
    public bool canDoRecipe
    {
        [Rva(0xd970f0)] get { throw new NoImpl(0xd970f0); }
    }
    public SandboxV3ProcessRecipeData firstRecipe
    {
        [Rva(0xd972f0)] get { throw new NoImpl(0xd972f0); }
    }
    public bool isSingleOutputRecipe
    {
        [Rva(0xd973d0)] get { return m_isSingleOutputRecipe; }
    }
    public bool registeredAsModifier
    {
        [Rva(0xd977b0)] get { return m_registeredAsModifier; }
        [Rva(0xd97b70)] set { throw new NoImpl(0xd97b70); }
    }
    public string ownerItemId
    {
        [Rva(0xd97430)] get { throw new NoImpl(0xd97430); }
    }
    public long attributeMask
    {
        [Rva(0xd97090)] get { return 0; }
    }
    public long abnormalFlagMask
    {
        [Rva(0xd96fd0)] get { return 2; }
    }
    public long abnormalImmuneMask
    {
        [Rva(0xd97030)] get { return 0; }
    }
    public long abnormalAntiMask
    {
        [Rva(0xd96eb0)] get { return 0; }
    }
    public long abnormalComboMask
    {
        [Rva(0xd96f70)] get { return 0; }
    }
    public long abnormalComboImmuneMask
    {
        [Rva(0xd96f10)] get { return 0; }
    }
    [Rva(0xd95590)] public override void AssignData(Blackboard blackboard) { throw new NoImpl(0xd95590); }
    [Rva(0xd95b30)] public int Compare(SandboxV3ProcessRecipeData x, SandboxV3ProcessRecipeData y) { throw new NoImpl(0xd95b30); }
    [Rva(0xd96930)] public void _NoticeProcessStopWorking() { throw new NoImpl(0xd96930); }
    [Rva(0xd96780)] public void _CalculateIsSingleOutputRecipe() { throw new NoImpl(0xd96780); }
    [Rva(0xd96300)] public void SwitchRecipe(int index, bool init) { throw new NoImpl(0xd96300); }
    [Rva(0xd96220)] public void SwitchRecipeImp(int index) { throw new NoImpl(0xd96220); }
    [Rva(0xd95be0)] public SandboxV3ProcessRecipeData GetRecipeAt(int index) { throw new NoImpl(0xd95be0); }
    [Rva(0xd96170)] public void SetProcessEnabled(bool flag) { throw new NoImpl(0xd96170); }
    [Rva(0xd96b70)] public void _OnTakeDamage(object arg) { throw new NoImpl(0xd96b70); }
    [Rva(0xd95da0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xd95da0); }
    [Rva(0xd95cc0)] public bool GetValue(AttributeType attributeType, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xd95cc0); }
    [Rva(0xd96c00)] public SandboxV3RecipeHolder() { throw new NoImpl(0xd96c00); }

    public enum RecipeType
    {
        PROCESS = 0,
        SERVICE = 1,
    }
}
