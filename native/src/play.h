#pragma once
#include "trace/il2cpp_runtime.h"
#include <nlohmann/json.hpp>
void playHooks();                              // 挂上记录和按方案操作的钩子（整个进程一次）
void playStart(const nlohmann::json& job);     // 下一局打什么
bool playBegan(); bool playDone(); nlohmann::json playResult();
void battleReady(ark::il2cpp::Runtime& rt);    // 开战第一帧：核对画面大小、精简主循环、固定每帧时间
