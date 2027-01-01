using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BaseFunctionPreviewData
{
    public string previewId;
    public int previewValue;
    public SandboxV2BaseUpdateFunctionPreviewDetailData detailData;

    [Rva(0x52acc0)] public SandboxV2BaseFunctionPreviewData() { }
}
