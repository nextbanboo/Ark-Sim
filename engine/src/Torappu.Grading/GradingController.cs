namespace Torappu.Grading;

/// <summary>画质分级，只管画面。逻辑里唯一的用处是决定特效要不要降细节，这里一律答“不用降”</summary>
public partial class GradingController : Singleton<GradingController>
{
    [Rva(0x3845500)] [Visual] public bool GetGradingSetting(int param) { return true; }
    [Rva(0x38474b0)] [Visual] public GradingController() { }
}
