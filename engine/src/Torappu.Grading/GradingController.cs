namespace Torappu.Grading;

/// <summary>Quality level, visual only. Its one use in logic is deciding whether effects reduce detail; always answer "no" here</summary>
public partial class GradingController : Singleton<GradingController>
{
    [Rva(0x3845500)] [Visual] public bool GetGradingSetting(int param) { return true; }
    [Rva(0x38474b0)] [Visual] public GradingController() { }
}
